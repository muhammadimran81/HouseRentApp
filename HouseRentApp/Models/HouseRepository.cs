using HouseRentApp.Data;
using HouseRentApp.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Net;

namespace HouseRentApp.Models
{
    public interface IHouseRepository
    {
        Task<List<HouseDto>> GetAll();
        Task<HouseDetailDto?> Get(int id);
        Task<HouseDetailDto> Add(HouseDetailDto housedto);
        Task<HouseDetailDto?> Update(HouseDetailDto housedto);               
        Task<bool> Delete(int id);
    }
    public class HouseRepository:IHouseRepository
    {
        private readonly HouseDBContext context;

        public HouseRepository(HouseDBContext context)
        {
            this.context = context;
        }
        private static HouseDetailDto EntityToDetailDto(HouseEntity e)
        {
            return new HouseDetailDto(e.Id, e.Address, e.Country, e.Description, e.Price, e.Photo);
        }

        private static void DtoToEntity(HouseDetailDto dto, HouseEntity e)
        {
            e.Address = dto.Address;
            e.Country = dto.Country;
            e.Description = dto.Description;
            e.Price = dto.Price;
            e.Photo = dto.Photo;
        }

       

        public async Task<List<HouseDto>> GetAll()
        {
            return await context.Houses.Select(h => new HouseDto(h.Id, h.Address, h.Address, h.Price)).ToListAsync();
        }

        public async Task<HouseDetailDto?> Get(int id)
        {
            var entity = await context.Houses.SingleOrDefaultAsync(h => h.Id == id);
            if (entity == null)
                return null;
            return EntityToDetailDto(entity);
        }

        //  ADD Method
        public async Task<HouseDetailDto> Add(HouseDetailDto houseDetailDto)
        {
            //  Map DTO to Entity
            var newHouseEntity = new HouseEntity();
            DtoToEntity(houseDetailDto, newHouseEntity);

            //  Add to DbContext & Save
            await context.Houses.AddAsync(newHouseEntity);
            await context.SaveChangesAsync();

            //  Return DTO with newly generated Id
            //houseDetailDto.Id = newHouseEntity.Id;
            //  Step 3 - Create NEW DTO object with generated Id
            //var houseDetail = houseDetailDto with { Id = newHouseEntity.Id };
            //return houseDetail;
            return EntityToDetailDto(newHouseEntity);

        }        

        public async Task<HouseDetailDto?> Update(HouseDetailDto houseDetailDto)
        {
            //  Fetch existing entity from DB
            var existingHouse = await context.Houses
                                              .FirstOrDefaultAsync(h => h.Id == houseDetailDto.Id);

            if (existingHouse == null)
                return null;
            DtoToEntity(houseDetailDto, existingHouse);
            //context.Entry(existingHouse).State = EntityState.Modified;

            //  Save changes
            await context.SaveChangesAsync();
            //return houseDetailDto;                           //  Return updated DTO
            return EntityToDetailDto(existingHouse);
        }

        //  DELETE Method
        public async Task<bool> Delete(int id)
        {
            //  Fetch entity from DB
            var houseEntity = await context.Houses
                                            .FirstOrDefaultAsync(h => h.Id == id);

            //  Return false if not found
            if (houseEntity == null)
                return false;

            //  Remove & Save
            context.Houses.Remove(houseEntity);
            await context.SaveChangesAsync();

            return true;                                    //  Return true on success
        }

    }
}

using JwtExample.Interfaces;
using JwtExample.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JwtExample.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repository;

        public RoomService(IRoomRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Room>> GetRoomsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Room> CreateRoomAsync(Room room)
        {
            return await _repository.AddAsync(room);
        }

        public async Task<bool> UpdateRoomAsync(int id, Room room)
        {
            if (id != room.Id) return false;

            await _repository.UpdateAsync(room);
            return true;
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _repository.GetByIdAsync(id);
            if (room == null) return false;

            await _repository.DeleteAsync(room);
            return true;
        }
    }
}

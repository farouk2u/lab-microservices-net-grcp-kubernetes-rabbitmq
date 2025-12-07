namespace PlatformService.SyncDataServices.Grpc;

using AutoMapper;
using global::Grpc.Core;
using PlatformService.Data;
using PlatformService.Models;

public class GrpcPlatformService : GrpcPlatform.GrpcPlatformBase
{
    private readonly ILogger<GrpcPlatformService> _logger;
    private readonly IMapper _mapper;
    private readonly IPlatformRepository _repository;
    public GrpcPlatformService(ILogger<GrpcPlatformService> logger, IMapper mapper, IPlatformRepository repository)
    {
       _logger = logger;
       _mapper = mapper;
       _repository = repository;
    }



      public override Task<PlatformResponse> GetAllPlatforms(GetAllRequest request, ServerCallContext context)
      {
          var response = new PlatformResponse();
          var platforms = _repository.GetAllPlatforms();

          foreach(var plat in platforms)
          {
              response.Platform.Add(_mapper.Map<GrpcPlatformModel>(plat));
          }

          return Task.FromResult(response);
      }
    
} 
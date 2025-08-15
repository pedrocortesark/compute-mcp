using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using Rhino.Compute;
using Rhino.Geometry;
using RhinoComputeMCP.Services;

namespace RhinoComputeMCP.Tools
{
    [McpServerToolType]
    public class MeshTools
    {
        private readonly IComputeService computeService;

        public MeshTools(IComputeService computeService)
        {
            this.computeService = computeService;
        }
        
        [McpServerTool, Description("Create a mesh from a closed polyline using Rhino Compute.")]
        public string CreateFromBrep()
        {
            var sphere = new Sphere(Point3d.Origin, 12);
            var sphereAsBrep = sphere.ToBrep();
            var mesh = computeService.CreateFromBrep(sphereAsBrep);
            return JsonSerializer.Serialize(mesh);
        }
    }
}

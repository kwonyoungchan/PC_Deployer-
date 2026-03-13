using System.Linq;
using System.Xml.Linq;
using PC_Deployer.Models;

namespace PC_Deployer.Services
{
    public static class ConfigGenerator
    {
        public static string GenerateAppConfig(PcNode pc)
        {
            XElement root = new XElement("PCConfiguration",
                new XAttribute("PCName", pc.Name),
                new XAttribute("LocalIp", pc.IpAddress),
                new XElement("Endpoints",
                    pc.Endpoints.Select(ep => new XElement("Endpoint",
                        new XAttribute("Name", ep.Name),
                        new XAttribute("Direction", ep.Direction.ToString()),
                        new XAttribute("Protocol", ep.Protocol.ToString()),
                        new XAttribute("TargetIp", ep.IpAddress),
                        new XAttribute("RecvPort", ep.RecvPort),
                        new XAttribute("SendPort", ep.SendPort)
                    ))
                )
            );

            // 포맷팅 적용하여 XML 문자열 반환
            return root.ToString();
        }
    }
}
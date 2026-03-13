using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace PC_Deployer.Models
{
    [XmlRoot("ProjectConfig")]
    public class ProjectConfig
    {
        [XmlElement("Metadata")]
        public ProjectMetadata Metadata { get; set; } = new ProjectMetadata();

        [XmlArray("Groups")]
        [XmlArrayItem("Group")]
        public List<PcGroup> Groups { get; set; } = new List<PcGroup>();
    }

    public class ProjectMetadata
    {
        public string ProjectName { get; set; } = "NewProject";
        public string Description { get; set; } = "";
        public string Version { get; set; } = "";
        public string BuildDate { get; set; } = "";
    }

    public class PcGroup
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "new_group";

        [XmlAttribute("Description")]
        public string Description { get; set; } = "";

        [XmlAttribute("Color")]
        public string ColorHex { get; set; } = "#FFFFFF";

        [XmlArray("PcNodes")]
        [XmlArrayItem("PcNode")]
        public List<PcNode> Pcs { get; set; } = new List<PcNode>();
    }

    public class PcNode
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "New_PC";

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; } = "192.168.0.1";

        [XmlAttribute("Description")]
        public string Description { get; set; } = "";

        [XmlIgnore]
        public bool IsValid { get; set; } = true;

        [XmlArray("Endpoints")]
        [XmlArrayItem("Endpoint")]
        public List<EndpointConfig> Endpoints { get; set; } = new List<EndpointConfig>();
    }

    public enum CommDirection
    {
        [XmlEnum("Simplex")]
        Simplex,
        [XmlEnum("Duplex")]
        Duplex
    }

    public enum CommProtocol
    {
        [XmlEnum("UDP")]
        UDP,
        [XmlEnum("TCP")]
        TCP
    }

    public class EndpointConfig
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "New_Endpoint";

        [XmlAttribute("Direction")]
        public CommDirection Direction { get; set; } = CommDirection.Duplex;

        [XmlAttribute("Protocol")]
        public CommProtocol Protocol { get; set; } = CommProtocol.UDP;

        [XmlAttribute("IsLoopback")]
        public bool IsLoopback { get; set; } = false;

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; } = "";

        [XmlAttribute("RecvPort")]
        public int RecvPort { get; set; } = 0;

        [XmlAttribute("SendPort")]
        public int SendPort { get; set; } = 0;
    }
}
using Rocket.API;
using System.Xml.Serialization;

namespace MilaGarageLite
{
    public class MilaGarageLiteConfiguration : IRocketPluginConfiguration
    {
        public GeneralSettings General { get; set; }

        public void LoadDefaults()
        {
            General = new GeneralSettings();
        }
    }

    public class GeneralSettings
    {
        [XmlAttribute]
        public int DefaultMaxSlots { get; set; } = 2;
        public string SlotPermissionPrefix { get; set; } = "milagarage.slot.";
        public int VehiclesPerPageInList { get; set; } = 5;
    }
}
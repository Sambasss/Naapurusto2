using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace NaapurustoSovellus
{
    public interface ITulostettava
    {

        void TulostaTiedot();
        string GetTunniste();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IconDisplayerManager
{
    public static int IconAnimation(PokemonId id)
    {
        if (id == PokemonId.Zubat || id == PokemonId.Golbat || id == PokemonId.Crobat)
        { return 0; }

        else if (id == PokemonId.Pidgey || id == PokemonId.Pidgeotto || id == PokemonId.Pidgeot || id == PokemonId.Spearow || id == PokemonId.Fearow || 
            //id == PokemonId.Doduo
            //|| id == PokemonId.Dodrio || id == PokemonId.Aerodactyl || id == PokemonId.Articuno || id == PokemonId.Zapdos || id == PokemonId.Moltres || 
            id == PokemonId.Hoothoot
            || id == PokemonId.Noctowl 
            //|| id == PokemonId.Togetic || id == PokemonId.Natu || id == PokemonId.Xatu || id == PokemonId.Murkrow || id == PokemonId.Skarmory
            )
        { return 1; }

        else if (id == PokemonId.Beedrill 
            //|| id == PokemonId.Paras || id == PokemonId.Parasect || id == PokemonId.Scyther || id == PokemonId.Pinsir 
            || id == PokemonId.Ledyba
            || id == PokemonId.Ledian || id == PokemonId.Spinarak || id == PokemonId.Ariados 
            //|| id == PokemonId.Yanma || id == PokemonId.Pineco || id == PokemonId.Forretress
            //|| id == PokemonId.Gligar || id == PokemonId.Scizor || id == PokemonId.Shuckle || id == PokemonId.Heracross
            )
        { return 2; }

        //else if (id == PokemonId.Bulbasaur || id == PokemonId.Ivysaur || id == PokemonId.Venusaur)
        //{ return 3; }

        else if (id == PokemonId.Butterfree 
            //|| id == PokemonId.Venomoth
            )
        { return 4; }

        //else if (id == PokemonId.Charmander || id == PokemonId.Charmeleon)
        //{ return 5; }

        //else if (id == PokemonId.Ponyta || id == PokemonId.Rapidash || id == PokemonId.Rhyhorn || id == PokemonId.Tauros || id == PokemonId.Girafarig || id == PokemonId.Swinub
        //    || id == PokemonId.Piloswine || id == PokemonId.Phanpy || id == PokemonId.Donphan || id == PokemonId.Stantler || id == PokemonId.Miltank)
        //{ return 6; }

        //else if (id == PokemonId.Diglett || id == PokemonId.Dugtrio)
        //{ return 7; }

        else if (id == PokemonId.Rattata || id == PokemonId.Raticate || id == PokemonId.NidoranFemail || id == PokemonId.Nidorina || id == PokemonId.NidoranMail || id == PokemonId.Nidorino
            //|| id == PokemonId.Vulpix || id == PokemonId.Ninetales || id == PokemonId.Meowth || id == PokemonId.Persian || id == PokemonId.Growlithe || id == PokemonId.Arcanine || id == PokemonId.Eevee
            //|| id == PokemonId.Vaporeon || id == PokemonId.Jolteon || id == PokemonId.Flareon 
            || id == PokemonId.Cyndaquil || id == PokemonId.Quilava || id == PokemonId.Typhlosion || id == PokemonId.Sentret
            || id == PokemonId.Furret 
            //|| id == PokemonId.Maree || id == PokemonId.Espeon || id == PokemonId.Umbreon || id == PokemonId.Sneasel || id == PokemonId.Houndour || id == PokemonId.Houndoom || id == PokemonId.Raikou
            //|| id == PokemonId.Entei || id == PokemonId.Suicune
            )
        { return 8; }

        //else if (id == PokemonId.Charizard || id == PokemonId.Dragonite || id == PokemonId.Kingdra)
        //{ return 9; }

        else if (id == PokemonId.None) // 알에 대한 아이디가 없어서 None에 붙임
        { return 10; }

        //else if (id == PokemonId.Clefairy || id == PokemonId.Clefable || id == PokemonId.Chansey || id == PokemonId.Cleffa || id == PokemonId.Togepi || id == PokemonId.Blissey)
        //{ return 11; }

        //else if (id == PokemonId.Jigglypuff || id == PokemonId.Wigglytuff || id == PokemonId.Igglybuff || id == PokemonId.Marill || id == PokemonId.Azumarill)
        //{ return 12; }

        //else if (id == PokemonId.Mankey || id == PokemonId.Primeape || id == PokemonId.Machop || id == PokemonId.Machoke || id == PokemonId.Machamp || id == PokemonId.Hitmonlee
        //    || id == PokemonId.Hitmonchan || id == PokemonId.Tyrogue || id == PokemonId.Hitmontop)
        //{ return 13; }

        //else if (id == PokemonId.Horsea || id == PokemonId.Seadra || id == PokemonId.Goldeen || id == PokemonId.Seaking || id == PokemonId.Magikarp || id == PokemonId.Chinchou
        //    || id == PokemonId.Lanturn || id == PokemonId.Qwilfish || id == PokemonId.Remoraid || id == PokemonId.Octillery || id == PokemonId.Mantine)
        //{ return 14; }

        //else if (id == PokemonId.Geodude || id == PokemonId.Graveler || id == PokemonId.Golem)
        //{ return 15; }

        //else if (id == PokemonId.Gastly || id == PokemonId.Haunter || id == PokemonId.Gengar || id == PokemonId.Misdreavus || id == PokemonId.Wobbuffet)
        //{ return 16; }

        //else if (id == PokemonId.Gyarados)
        //{ return 17; }

        //else if (id == PokemonId.Ho_Oh)
        //{ return 18; }

        //else if (id == PokemonId.Abra || id == PokemonId.Kadabra || id == PokemonId.Alakazam || id == PokemonId.Drowzee || id == PokemonId.Hypno || id == PokemonId.Mr_Mime
        //    || id == PokemonId.Jynx || id == PokemonId.Electabuzz || id == PokemonId.Magmar || id == PokemonId.Mewtwo || id == PokemonId.Mew || id == PokemonId.Smoochum || id == PokemonId.Elekid || id == PokemonId.Magby
        //    || id == PokemonId.Celebi)
        //{ return 19; }

        //else if (id == PokemonId.Grimer || id == PokemonId.Muk || id == PokemonId.Koffing || id == PokemonId.Weezing || id == PokemonId.Ditto || id == PokemonId.Slugma || id == PokemonId.Magcargo)
        //{ return 20; }

        //else if (id == PokemonId.Seel || id == PokemonId.Dewgong || id == PokemonId.Lapras)
        //{ return 21; }

        else if (id == PokemonId.Caterpie || id == PokemonId.Metapod || id == PokemonId.Weedle || id == PokemonId.Kakuna 
            //|| id == PokemonId.Venonat
            )
        { return 22; }

        //else if (id == PokemonId.Lugia)
        //{ return 23; }

        else if (id == PokemonId.Sandshrew || id == PokemonId.Sandslash || id == PokemonId.Nidoqueen || id == PokemonId.Nidoking 
            //|| id == PokemonId.Psyduck || id == PokemonId.Golduck
            //|| id == PokemonId.Cubone || id == PokemonId.Marowak || id == PokemonId.Lickitung || id == PokemonId.Rhydon || id == PokemonId.Kangaskhan 
            || id == PokemonId.Totodile || id == PokemonId.Croconaw || id == PokemonId.Feraligatr )
            //|| id == PokemonId.Flaaffy || id == PokemonId.Ampharos || id == PokemonId.Aipom || id == PokemonId.Wooper || id == PokemonId.Quagsire || id == PokemonId.Bull || id == PokemonId.Granbull
            //|| id == PokemonId.Teddiursa || id == PokemonId.Ursaring || id == PokemonId.Delibird || id == PokemonId.Stantler || id == PokemonId.Larvitar || id == PokemonId.Pupitar || id == PokemonId.Tyranitar)
        { return 24; }

        //else if (id == PokemonId.Magnemite || id == PokemonId.Magneton || id == PokemonId.Voltorb || id == PokemonId.Electrode || id == PokemonId.Porygon || id == PokemonId.Porygon2)
        //{ return 25; }

        else if (id == PokemonId.Pikachu || id == PokemonId.Raichu 
            //|| id == PokemonId.Pichu
            )
        { return 26; }

        else if (
            //id == PokemonId.Oddish || id == PokemonId.Gloom || id == PokemonId.Vileplume || id == PokemonId.Bellsprout || id == PokemonId.Weepinbell || id == PokemonId.Victreebel || id == PokemonId.Exeggcute || id == PokemonId.Exeggutor || id == PokemonId.Tangela
            //|| 
            id == PokemonId.Chikorita || id == PokemonId.Bayleef || id == PokemonId.Meganium 
            /*|| id == PokemonId.Bellossom || id == PokemonId.Hoppip || id == PokemonId.Skiploom || id == PokemonId.Jumpluff || id == PokemonId.Sunkern || id == PokemonId.Sunflora*/)
        { return 27; }

        //else if (id == PokemonId.Poliwag || id == PokemonId.Poliwhirl || id == PokemonId.Poliwrath || id == PokemonId.Politoed)
        //{ return 28; }

        //else if (id == PokemonId.Shellder || id == PokemonId.Cloyster || id == PokemonId.Krabby || id == PokemonId.Kingler || id == PokemonId.Omanyte || id == PokemonId.Omastar || id == PokemonId.Kabuto || id == PokemonId.Kabutops || id == PokemonId.Corsola)
        //{ return 29; }

        //else if (id == PokemonId.Slowpoke || id == PokemonId.Slowbro || id == PokemonId.Slowking)
        //{ return 30; }

        else if (id == PokemonId.Ekans || id == PokemonId.Arbok 
            //|| id == PokemonId.Onix || id == PokemonId.Dratini || id == PokemonId.Dragonair || id == PokemonId.Dunsparce || id == PokemonId.Steelix
            )
        { return 31; }

        //else if (id == PokemonId.Snorlax)
        //{ return 32; }

        //else if (id == PokemonId.Squirtle || id == PokemonId.Wartortle || id == PokemonId.Blastoise)
        //{ return 33; }

        //else if (id == PokemonId.Staryu || id == PokemonId.Starmie)
        //{ return 34; }

        //else if (id == PokemonId.Sudowoodo)
        //{ return 35; }

        //else if (id == PokemonId.Tentacool || id == PokemonId.Tentacruel)
        //{ return 36; }

        else
        { return 37; }
    }
}

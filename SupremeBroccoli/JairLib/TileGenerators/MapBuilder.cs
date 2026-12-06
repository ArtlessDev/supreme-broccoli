using CsvHelper;
using CsvHelper.Configuration;
using JairLib.Utility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using System.Globalization;

namespace JairLib.TileGenerators
{
    public class MapBuilder
    {
        public MapBuilder()
        {
            //var defaultFilePath = "C:\\Code\\Jamsepticeye-submission\\JamSepticEyeGame\\JamSepticEyeGame\\Content\\Sprites\\grayboxedMap.csv";
            //var defaultFilePath = "C:\\Code\\Jamsepticeye-submission\\JamSepticEyeGame\\JamSepticEyeGame\\Content\\Sprites\\grayboxedMap.csv";
            //var defaultFilePath = "C:\\Code\\Jamsepticeye-submission\\JamSepticEyeGame\\JamSepticEyeGame\\Content\\Sprites\\test.csv";
            
            //filePath = ".\\Content\\grayboxedMap.csv";
            filePath = "C:\\Code\\supreme-broccoli\\SupremeBroccoli\\SupremeBroccoli\\Content\\beastiary_map.csv";
            
            Spaces = new List<TileSpace>();
            HighlightSpaces = new List<TileSpace>();

            /// imports the csv, and fills the Spaces List to  
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
            };
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, config))
            {
                var numberOfRows = 0;
                while (csv.Read())
                {
                    var indexer = 0;

                    for (int i = 0; i < Globals.mapWidth; i++)
                    {
                        var csvSpaceValue = int.Parse(csv.GetField(indexer));

                        Spaces.Add(
                            new TileSpace(csvSpaceValue)
                            {
                                rectangle = new Rectangle(i * Globals.TileSize, numberOfRows * Globals.TileSize, Globals.TileSize, Globals.TileSize),
                                Position = new Vector2(i * Globals.TileSize, numberOfRows * Globals.TileSize)
                                //absolutePosition = new Vector3(i * 128, numberOfRows*128,0),
                            }
                        );

                        indexer++;
                    }
                    ///column needs to be the height value which is 40 in this case
                    /// rows need to be the width value, which in this case is 30
                    numberOfRows++;
                    columns = csv.ColumnCount;
                }
                rows = numberOfRows;

            }
        }

        public MapBuilder(string path, int _height, int _width)
        {
            filePath = path;
            Spaces = new List<TileSpace>();
            HighlightSpaces = new List<TileSpace>();

            /// imports the csv, and fills the Spaces List to  
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
            };
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, config))
            {
                var numberOfRows = 0;
                while (csv.Read())
                {
                    var indexer = 0;

                    for (int i = 0; i < _width; i++)
                    {
                        var csvSpaceValue = int.Parse(csv.GetField(indexer));

                        Spaces.Add(
                            new TileSpace(csvSpaceValue)
                            {
                                rectangle = new Rectangle(i * Globals.TileSize, numberOfRows * Globals.TileSize, Globals.TileSize, Globals.TileSize),
                                Position = new Vector2(i * Globals.TileSize, numberOfRows * Globals.TileSize)
                                //absolutePosition = new Vector3(i * 128, numberOfRows*128,0),
                            }
                        );

                        indexer++;
                    }
                    ///column needs to be the height value which is 40 in this case
                    /// rows need to be the width value, which in this case is 30
                    numberOfRows++;
                    columns = csv.ColumnCount;
                }
                rows = numberOfRows;

            }
        }

        public string filePath{ get; set; }
        public List<TileSpace> Spaces { get; set; }
        public List<TileSpace> HighlightSpaces { get; set; }
        public int rows { get; set; }
        public int columns { get; set; }
        public static CsvReader csvFileReader {  get; set; }
        public float CustomLayerDepth { get; set; }
        public List<TileSpace> Update(GameTime gameTime, MapLayer mapLayer)
        {
            //CustomLayerDepth = ;
            foreach (var space in this.Spaces)
            {
                if(mapLayer == MapLayer.Background)
                {
                    space.CustomLayerDepth = .005f;
                }
                else if (mapLayer == MapLayer.Foreground)
                {
                    space.CustomLayerDepth = .995f;
                }
                else
                {
                    space.CustomLayerDepth = space.rectangle.Y / 10000f;


                    if (space.CustomLayerDepth < .005f)
                        space.CustomLayerDepth = .005f;

                }
            }
            return Spaces;
        }

        public void DrawMapFromList(SpriteBatch _spriteBatch)
        {
            if (Spaces == null)
                return;

            var indexer = 0;

            var origin = new Vector2(0, 0);
            var scale = new Vector2(1f, 1f);
            var rotation = 0f;

            ///currently will make a square and does not fill out the entire map, the map is however coming in correctly and has 1200 values
            for (int down = 0; down < rows; down++)
            {
                for (int left = 0; left < columns; left++)
                {
                    TileSpace t = Spaces[indexer];
                    var position = new Vector2(t.rectangle.X, t.rectangle.Y);
                    //_spriteBatch.Draw(Spaces[indexer].texture, new Vector2(t.rectangle.X, t.rectangle.Y), , t.color,);
                    _spriteBatch.Draw(Spaces[indexer].texture, position, Color.White, rotation, origin, scale, SpriteEffects.None, t.CustomLayerDepth);
                    indexer++;
                }
            }
            
        }

        public void DrawHighlightMapFromList(SpriteBatch _spriteBatch)
        {
            if (Spaces == null)
                return;

            var indexer = 0;

            ///currently will make a square and does not fill out the entire map, the map is however coming in correctly and has 1200 values
            for (int down = 0; down < rows; down++)
            {
                for (int left = 0; left < columns; left++)
                {
                    TileSpace t = HighlightSpaces[indexer];
                    _spriteBatch.Draw(HighlightSpaces[indexer].texture, new Vector2(t.rectangle.X, t.rectangle.Y), t.color);
                    //_spriteBatch.Draw(Spaces[indexer].texture, new Vector2(32 * left, 32 * down), Color.White);
                    indexer++;
                }
            }
        }
    }
}

using System;
using System.Threading.Tasks;
using Discord;
using Discord.WebSocket;
using OurModerator;

namespace OurModerator
{
    /// <summary>
    /// This is OurModerationMain{}. It is the Main Class where all the Main Bot Code and its functions are defined + Executed.
    /// </summary>
    public class OurModeratorMain
    {
        // Initialize the client

        /// <summary>
        /// This is a field. It does stuff.
        /// </summary>
        public static DiscordSocketClient _BOT =
        
        new DiscordSocketClient
        (
            new DiscordSocketConfig
            {
                LogLevel = LogSeverity.Info
            }
        );

        // Main Task Method Which Runs + Starts the Bot Instance.

        /// <summary>
        /// Main Method. Calls the StartBot(); method which takes a Initialized DiscordBotClient and does stuff with it.
        /// </summary>
        public static async Task Main(string[] args)
        {
            Random r = new Random(42);
            Console.WriteLine(r.Next());
            await StartBot(_BOT);
        }
            
        /// <summary>
        /// This is StartBot(). This method Logins % Runs the Bot. And the Bot does stuff.
        /// </summary>
        public static async Task StartBot(DiscordSocketClient _BOT_CLIENT)
        {
            // Log messages to console
            _BOT_CLIENT.Log += new Func<LogMessage, Task>(LogAsync);

            // Login to Discord
            await _BOT_CLIENT.LoginAsync(TokenType.Bot, BOT.BotConfig.BOT_TOKEN);

            // Start the connection
            await _BOT_CLIENT.StartAsync();

            // Prevent application from exiting
            await Task.Delay(-1);
        }

        /// <summary>
        /// This is LogAsync(); It Logs the Discord Status/Info to Console. Which are used to do stuff.
        /// </summary>
        private static Task LogAsync(LogMessage log)
        {
            Console.WriteLine(log.ToString());
            return Task.CompletedTask;
        }
    }
}
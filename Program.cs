// Log a new event
string logFile = "log.txt";
string timestamp = DateTime.Now.ToString("hh:mm:ss");
string readResult;
bool validEntry = false;

do {
   Console.Clear();
   Console.WriteLine("Clear log first? (y/n)");
   readResult = (Console.ReadLine() ?? String.Empty).Trim().ToLower();

    if (readResult == "y") {
        File.WriteAllText(logFile, $"[{timestamp}] Application Started\n");
        validEntry = true;
    }

    else if (readResult == "n") {
        File.AppendAllText(logFile, $"[{timestamp}] Application Started\n");
        validEntry = true;
    }
} while(!validEntry);

Console.WriteLine("Event logged.\n");

if (File.Exists(logFile)) {
    // Read back every logged event
    Console.WriteLine("Event history:");

    using StreamReader reader = new StreamReader(logFile);
    string line;

    while ((line = reader.ReadLine()) != null) {
        Console.WriteLine(line);
    }

    // Count the logged events
    string[] allLines = File.ReadAllLines(logFile);
    Console.WriteLine($"\nTotal events logged: {allLines.Length}");
}

else {
    Console.WriteLine("File not found.");
}
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices; 
using System.Linq;

public class Program {
    
    public static void Main(string[] args) {
        Console.WriteLine("Starting flourine compiler");
        if ( args.Length == 0 || !File.Exists(args[0])) {
            Console.WriteLine("Invalid file at argument 0");
            Environment.Exit(1);
        }
        string fileS = File.ReadAllText(args[0]);
        string[] file = fileS.Select(c => c.ToString()).ToArray();
        List<string> tokens = new List<string>();
        string temp = "";

        for (int i = 0; i < file.Length; i++) {
            if ("(){}[].;+-=/#*!\"\\\n \t".Contains(file[i])) {
                if (temp != "") {
                    tokens.Add(temp);
                    temp = "";
                }
                temp = "";
                if (file[i] == " ") {
                    temp = temp + ",SPC";
                } else if (file[i] == "\n") {
                    temp = temp + ",NLN";
                } else if(file[i] == "\t") {
    
                } else {
                    temp = temp + file[i];
                    temp = "";
                }
                tokens.Add(temp);
            } else {
                temp = temp + "," + file[i];
            }
        }

        File.Create("construct1.flrcon").Close();
        File.WriteAllText("construct1.flrcon", string.Concat(tokens));
        Console.WriteLine("Generated first construct");

        for (int i = 0; i < string.Concat(tokens).Length; i++) {
            tokens.
        }
    }
}

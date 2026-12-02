let input = System.IO.File.ReadAllText "input.txt" |> _.Trim()
let programAsIndexes = input |> Seq.map "roygbv".IndexOf |> Seq.toList

let distance (a, b) = (b - a + 5) % 6 + 1

let sumDistance colorIndexes =
    0 :: colorIndexes |> List.pairwise |> List.sumBy distance

printfn "Part 1: %d" (sumDistance programAsIndexes)
printfn "Part 2: %d" (programAsIndexes |> List.sortByDescending (fun x -> distance (0, x)) |> sumDistance)

open System.IO

let counts = File.ReadAllLines "input.txt" |> Array.map int |> Array.countBy id

let part1 =
    counts
    |> Array.sortByDescending snd
    |> Array.truncate 3
    |> Array.fold (fun acc (n, _) -> acc * n) 1

let part2 =
    counts
    |> Array.sortBy snd
    |> Array.truncate 3
    |> Array.fold (fun acc (n, _) -> acc * n) 1

printfn "%A" part1
printfn "%A" part2

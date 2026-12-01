open System.IO

let counts = File.ReadAllLines "input.txt" |> Array.map int |> Array.countBy id

let productOfTop3 array =
    array |> Array.truncate 3 |> Array.fold (fun acc (n, _) -> acc * n) 1

printfn "Part 1: %A" (counts |> Array.sortByDescending snd |> productOfTop3)
printfn "Part 2: %A" (counts |> Array.sortBy snd |> productOfTop3)

let lines = System.IO.File.ReadAllLines "input.txt"

let findPatternLength (str: string) =
    seq { 1 .. str.Length - 1 }
    |> Seq.tryFind (fun len ->
        let pattern = Array.create len '?'

        seq { 0 .. str.Length - 1 }
        |> Seq.forall (fun i ->
            let index = i % len

            if pattern.[index] = '?' then
                pattern.[index] <- str.[i]
                true
            else
                str.[i] = '?' || pattern.[index] = str.[i]))
    |> Option.defaultValue str.Length

printfn "Part 1: %d" (lines |> Array.sumBy findPatternLength)
printfn "Part 2: %d" (lines |> String.concat "" |> findPatternLength)

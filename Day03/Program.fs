open System.IO

let grid =
    File.ReadAllLines "input.txt"
    |> Array.map (fun line -> line |> Seq.map (fun c -> c = '#') |> Seq.toArray)

let yMax = grid.Length - 1
let xMax = grid.[0].Length - 1

let isTree x y = grid[y][x]

let isSquare topX topY xOffset yOffset =
    isTree topX topY
    && isTree (topX + xOffset) (topY + yOffset)
    && isTree (topX + xOffset - yOffset) (topY + yOffset + xOffset)
    && isTree (topX - yOffset) (topY + xOffset)

let part1 =
    seq {
        for y in 0..yMax do
            for x in 0..xMax do
                if grid[y][x] then
                    let maxSize = min (xMax - x) (yMax - y)

                    for size in 1..maxSize do
                        if isSquare x y size 0 then
                            yield ()
    }
    |> Seq.length

let part2 =
    seq {
        for y in 0..yMax do
            for x in 0..xMax do
                if isTree x y then
                    let maxYOffset = min x (yMax - y - 1)

                    for yOffset in 0..maxYOffset do
                        let maxXOffset = min (xMax - x) (yMax - y - yOffset)

                        for xOffset in 1..maxXOffset do
                            if isSquare x y xOffset yOffset then
                                yield ()
    }
    |> Seq.length

printfn "%A" part1
printfn "%A" part2

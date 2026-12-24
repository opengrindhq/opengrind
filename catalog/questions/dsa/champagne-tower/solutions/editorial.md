## Pour one cup at a time

A glass deep in the tower can be reached by many paths. Liquid gets there only after the glasses above it fill, and they don't all fill together.

The direct way is to act it out. Pour one cup into the top glass, then settle the tower from the top down. Any glass over one cup keeps one and passes half of its extra to each glass below. Then pour the next cup.

The picture below pours 6 cups and asks about glass 1 of row 3. Watch how far down each new cup gets.

<figure data-figure="cup-by-cup"></figure>

This is correct, because it does what the glasses do. But every cup means another walk over the tower, about `query_row²` glasses. That is O(poured × query_row²) time, and `poured` can be a billion. It keeps every glass, so it uses O(query_row²) space.

## Pass the inflow down one row at a time

Look at what one glass does over the whole pour. It keeps the first cup that reaches it and passes on the rest. So what it passes on depends only on the total that arrives, not on when each part came.

That means all the cups can be poured at once. If `arrived` is the total that reaches a glass, its extra is `max(0, arrived - 1)`, and half of that goes to each glass below.

Only the order matters. A glass's total must be complete before we split its extra. Liquid only moves down, so we finish one row before starting the next. Working out each row from the finished one above it is dynamic programming.

In the picture below, a number is everything that arrives in a glass. Watch the middle glass of row 2. Its number appears only after both glasses above it are settled.

<figure data-figure="all-at-once"></figure>

At the end, the glass we want may have received more than one cup. It still holds only one, so return `min(1, inflow[query_glass])`.

### Why it's correct

The top glass's total is known: it is `poured`. Once every total in a row is known, each glass there sends down exactly what the real glass would. So every total in the next row is right too, and this carries on down to the row we want.

Two slips are easy to make. The first is to cut a total down to one cup before working out its extra. The extra is then always zero, and nothing ever leaves the top glass. The second is to forget `max(0, …)`. A glass with 0.75 cups would then pass on -0.125 to each side, and take liquid away from the glasses below. In the example, the answer would come out as 0.125 in place of 0.25.

### Cost

Row `r` has `r + 1` glasses, and each is settled once with constant work. Going down to row 99 takes 4,950 of these, however many cups are poured. So the time is O(query_row²). Only the current row and the one below it are kept, so the space is O(query_row).

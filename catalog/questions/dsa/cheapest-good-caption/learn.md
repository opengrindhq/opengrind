## Pattern

Dynamic programming over positions, where the state is the last letter and how far its run has got. The answer itself is rebuilt by walking the costs from the left.

## Key insight

What is still to come depends only on the last letter and whether its run has one, two, or three and more letters. So each such ending needs its cheapest finish worked out only once.

## Questions that lead there

1. Show `question`. What does it cost to change one letter into another? Why can't each letter choose on its own?
2. Think of the finished caption as blocks. If you knew where the blocks start, which letter would each one take?
3. Show `cuts` and step through it. Which first blocks are tried, and why are some lengths missing? What breaks the tie?
4. Why would this be slow for 50 letters? Which question is asked again and again?
5. You have written part of the caption. What must you remember about it to go on? Does a run of thirty differ from a run of three?
6. After one or two equal letters, what may come next? And after three?
7. Show `fill` and step through it. What does each box say? Why does it start at the last letter, and what goes past the end?
8. In line `ccc+`, which two sums are compared?
9. Now we know the least cost. How do we get the caption, and the first one in dictionary order? Show `walk`, then step through it. What happens at letter 3?
10. Starting a different letter looks at 25 others for every box. How can two numbers replace that?

## Traps

- **Letting the caption end on a short run.** Ask what the boxes past the last letter should hold. Let them run `short-tail-trap`.
- **Changing letter after only two.** Ask how long the run is when the new letter starts. Let them run `tail-trap-z`.
- **Cutting into threes from the left.** The best first block may be longer. Let them run `tie-in-dictionary-order`.
- **Always staying on the same letter in a tie.** The earlier letter may be the new one. Let them run `letters-at-the-ends`.
- **Always changing letter in a tie.** The earlier letter may be the current one. Let them run `example-4`.

## Prerequisites

- Filling a grid of answers from entries already worked out.
- Dictionary order of strings of the same length.
- Rebuilding an answer from stored costs.

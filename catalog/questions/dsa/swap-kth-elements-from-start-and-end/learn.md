## Pattern

Going straight to an element by its index. Turn "K places from this end" into an index, then swap in the array itself.

## Key insight

An index says how many elements stand before that one. Before position `K` from the start there are `K - 1` elements. Before position `K` from the end there are `N - K`, which is everything except the last `K`. So both indexes come from one subtraction each, with no walk along the array.

## Questions that lead there

1. Show `question`. Which two values should be swapped here? How did you find them?
2. If you find them by walking and counting from each end, how many elements could you pass in an array of 5,000?
3. What can an array do with an index that saves you the walk?
4. The first element has index 0. What does an index tell you about the elements before it?
5. Show `two-positions`, still at its start. Which value is `K` places from the start, and how many elements stand before it? Step to the blue value to check. So what is its index for any `K`?
6. Now count from the end. Which of the last `K` elements is the one we want? Step to the brace on the right to check.
7. How many elements stand before that one? Say it with `N` and `K` first, then finish `two-positions`.
8. What happens to the two indexes when `K` grows by one? Guess first, then show `every-k` and step to the row for `K = 3`.
9. Keep going. What would the swap do if both were the same element? And once they have passed each other? Step through the rest of `every-k` to check.
10. What if you use `K` itself as the index? Guess first, then step through `zero-based`.
11. How do you swap two values without losing one?

## Traps

- **Using K itself as an index.** Ask: "If K is 1, which element is that?" Let them run `zero-based-trap`.
- **Using N - K + 1 as an index.** That is the position counted from 1, so the index is one too large. Ask: "With 7 elements and K of 3, how many stand before the one you want?" Let them run `example-2`.
- **Losing a value in the swap.** Copying the second value over the first leaves the same value in both. Ask: "Where is the old first value now?" Let them run `two-elements`.
- **Testing only the middle position.** Ask: "Can a test pass if the code does nothing at all?" `middle-pick` does, and so does `all-same`.

## Prerequisites

- Lists or arrays, and reading an element by its index.
- Swapping two variables.

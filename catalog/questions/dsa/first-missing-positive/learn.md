## Pattern

Cyclic sort: when the values that matter are 1 to n, swap each one to its own index, so the list remembers what it holds.

## Key insight

The answer is at most n + 1, so only the values 1 to n matter. The list has n positions, one for each of them: value v belongs at index v - 1.

## Questions that lead there

1. Show `question`. How would you find the answer by hand?
2. Show `look-for-each`, then step through it. Which looks are made more than once?
3. With six values, what is the largest the answer could be? Why?
4. What does sorting save, and what does it cost? Show `sorted-walk` if they want to see it run.
5. We only ask "is this number here?". What answers that in one lookup? Show `ask-the-set`. Which limit does it break?
6. Which values are worth remembering, and how many positions does the list have?
7. If each value had its own index, where would 1 go? Where would 5 go? What about 9 and -3?
8. Show `send-home` and step once. A 5 came back in the swap. Should i move on yet?
9. Step through the rest. When may i move on?
10. Show `first-wrong-home`, then step through it. What does the wrong value at index 2 prove?
11. What if we moved on right after a swap? Show `one-swap-only`, then step through it.
12. The loop swaps many times at one index. Why is it still linear?

## Traps

- **Swapping once per index.** Ask: "The value that came back, did you look at it?" Let them run `one-pass-trap`.
- **Forgetting the answer n + 1.** Ask: "If the list holds 1, 2 and 3, what is the answer?" Let them run `full-run-trap`.
- **Two equal values swapping forever.** Ask what the swap does when a value's home already holds the same number. Let them run `all-equal`.
- **Using a value as an index before checking its range.** Let them run `overflow-edges`.

## Prerequisites

- Arrays, indices and swaps.
- Sorting and set lookups, for the simpler solutions.
- Counting a loop's steps by what each step uses up.

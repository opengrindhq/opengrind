## Pattern

One pass over a list that changes it in place, one pair at a time.

## Key insight

No position belongs to two pairs, so a swap never spoils an element that another pair needs. Each pair can be swapped right where it is, without a second list. A pair can start only before the last position, and that one test also leaves a lone last element alone.

## Questions that lead there

1. Show `question`. Which two elements trade places first? Which two come next?
2. What happens to the last element here, and why?
3. How would you do it with a second list? How much memory does that take?
4. Does swapping positions 0 and 1 change anything that positions 2 and 3 need?
5. So do you need the second list? Show `swap` at its start. What does `i` stand on, and what is right after it?
6. Once the first pair is swapped, where does the next one start? Step through `swap`.
7. Which is the last position where a pair could start? What goes wrong if `i` stands on the last position?
8. Where would `i` go after the last swap when the length is even? And when it is odd?
9. What if the loop stopped one position earlier? Show `even`, then step through it.
10. How many swaps are there for `n` elements, and what is stored besides the list?

## Traps

- **Stopping one position too early.** Ask which positions i visits in a list of four. Let them run `even-tail`, then show the picture of an early stop. An odd length won't catch it.
- **Looking for a partner that isn't there.** Ask what is right after the last position. Let them run `single`. Python and Java fail there with an error.
- **Moving i by one instead of two.** Ask which pairs position 1 would then be in. Let them run `example-1`: the 1 is carried to the end.
- **Subtracting one from an empty size in C++.** The size is unsigned, so 0 minus 1 is a huge number. Let them run `empty`.

## Prerequisites

- Lists, with positions counted from 0.
- Swapping two elements.
- A loop that moves by more than one.

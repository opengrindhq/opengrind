## Pattern

Binary addition by hand: work from the right end, and pass a one to the left until a bit can take it.

## Key insight

Adding one turns each 1 at the right end into 0, until the first 0 takes the one and becomes 1. Every bit to its left stays as it was. If there is no 0, the one goes off the left end and is dropped.

## Questions that lead there

1. Show `question`. Flip every bit of the top string yourself. What do you get, and what is left to do?
2. If you add one on paper, which end do you start from, and why?
3. A place holds only 0 or 1. What do you write when a place adds up to 2, and what goes to the next place?
4. Show `every-column`, and stop at its start. Why can the one we add be the first carry?
5. Step through it. What does each column do once the carry is 0?
6. So which bits does adding one really change? Where could the code stop?
7. Show `stop-early`, then step through it. Which bit takes the one, and why is nothing passed on after that?
8. What if every flipped bit is 1? Show `dropped-one`, then step through it. Where does the last one go?
9. How does the code know that no bit took the one?
10. Compare the answer with the input, from the input's last 1 to the end. What do you notice, and why?

## Traps

- **Keeping the extra bit at the front.** Ask how many bits the answer may have. Let them run `zeros-short`.
- **Passing the one along only once.** Ask what happens when the next bit is a 1 too. Let them run `example-2`.
- **Losing the zeros at the front.** This happens when the answer is printed as a number. Ask how long the answer must be. Let them run `example-4`.
- **Writing the last 1 when no bit can take it.** Ask where the walk is after the first place. Let them run `example-3`.

## Prerequisites

- Reading and changing a list by position, from the last item to the first.
- Binary place value: two in one place is worth one in the next place to the left.

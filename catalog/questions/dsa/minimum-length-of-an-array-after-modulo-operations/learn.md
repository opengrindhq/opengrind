## Pattern

Find what the moves can never undo, then count it instead of playing the moves.

## Key insight

The least value can clear every larger value without making a zero. If some value leaves a remainder when divided by it, that remainder is a new least value with no copy, and one value is left. Otherwise only the copies of the least value matter, and they pair up.

## Questions that lead there

1. Show `question`. How much shorter does one move make the list? What makes the moves run out?
2. So which value do we want to make as few of as possible?
3. What is 6 % 18? What is 18 % 6? Which one would you rather have in the list?
4. Which value in the list can drop all the larger ones? Show `clear-larger`, then step through its first two moves.
5. Now only copies of 6 are left. What does the next move have to do? Step to the end.
6. What if one value were 9 instead? What does 9 % 6 give, and how does it compare with the rest? Show `smaller-value`, then step through it.
7. Those are the only two endings. How could you tell which one you will get, without making a move?
8. When every value is a multiple of 6, can any order of moves make a value between 0 and 6?
9. What do you need to count, then? Show `count-copies`, then step through it. When can the pass stop early? Show `stop-early`.

## Traps

- **Rounding the pairs down.** Ask: "There is one copy of the least value. Where does it go?" Let them run `single-smallest-trap`, which gives 0 instead of 1.
- **Dividing the wrong way round.** Taking a multiple modulo the least value makes a zero and uses up a copy. Playing the moves that way gives 2 on `single-smallest-trap`, where the answer is 1.
- **Pairing the copies first.** Two equal values leave a zero, and nothing small is left to clear the rest. On `two-multiples` that gives 2 instead of 1.
- **Halving the whole length.** Only the copies of the least value cost anything. Let them run `odd-copies-multiples`, which gives 3 instead of 2.

## Prerequisites

- The remainder of a division, and that it is always less than the number you divide by.
- Multiples and divisors.
- A single pass over an array with a running count.

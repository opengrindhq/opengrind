## Pattern

Two queues, one for each party, where the two fronts meet and the earlier turn wins.

## Key insight

The best senator to ban is the next opponent due to vote, and he is always at the front of his party's line. The winner has used his vote, so he goes to the back with his turn number plus `n`.

## Questions that lead there

1. Show `question`. Who votes first, and whom could he ban?
2. Which opponent is the most dangerous one to leave alone? Why is it the next one due to vote?
3. Show `one-round`, then step through it. Why do seats 2 and 3 never vote?
4. At seat 4, where does the search go once it reaches the end?
5. With one `D` and 9,999 `R`s, what does each `R` do after the `D` is banned?
6. The search always finds the first opponent still waiting. How could you keep that senator ready, with no search?
7. Show `fronts` at its first step. Between two fronts, who votes first, and what happens to the other?
8. The winner will vote again next round. What turn number puts him after everyone who is waiting?
9. Step through the rest of `fronts`. Why does turn 4 beat the senator who won the first meeting?
10. What if the winner kept his old number? Show `old-number`, then step through it.
11. When do you stop, and which party do you return?

## Traps

- **Counting the parties.** Ask: "Four against four. Who wins?" Let them run `count-trap`.
- **Sending the winner back with his old number.** He votes twice in one round. Let them run `index-trap`, then use the picture from question 10.
- **Searching for the opponent every time.** It is correct but too slow. Let them run `skew-max`.

## Prerequisites

- A queue: take from the front and add to the back, both in constant time.
- Reading a string by position.

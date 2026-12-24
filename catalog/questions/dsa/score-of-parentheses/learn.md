## Pattern

Nested groups where each wrap multiplies what is inside, so one counter of open pairs replaces the recursion.

## Key insight

Only a bare pair creates points, and each pair around it doubles them. So a bare pair with d pairs around it adds two to the power of d, and nothing else adds anything.

## Questions that lead there

1. Show `question`. What is each of the two groups worth, and why?
2. How would you score a string by following the three rules as written? Where does one top-level group end?
3. What do you do with the inside of a wrapped group? Show `inside-out`, then step through it.
4. For 25 pairs nested in each other, how many times is the innermost bracket read?
5. Which part of the string creates points, and which part only changes them?
6. Show `doubled` up to the outer pair. Which bare pairs does it double? Now show the inner wrap. What is each bare pair worth?
7. So what is the one number you need when a bare pair closes?
8. Reading from left to right, how do you keep that number, and how do you notice a bare pair? Show `one-read`, then step through it.
9. What should the `)` of a wrap add? Show `wrap-scores-too`, and stop before the last step to let them guess.

## Traps

- **Adding at every closing bracket.** Ask: "What did this wrap double, and when did you count that?" Let them run `wrapped-pair`: it returns 5, not 4.
- **Counting every bare pair as 1.** Ask what the pair around both of them does. Let them run `wrapped-pair`: it returns 2, not 4.
- **Reading the depth before lowering it.** The bare pair counts itself as a wrap. Let them run `triple-wrap`: it returns 16, not 8.
- **Doubling an empty inside.** In the recursion, a bare pair then scores 0. Let them run `example-3`: it returns 0, not 3.

## Prerequisites

- Reading balanced brackets with a counter of open pairs.
- Powers of two, and the basics of recursion.

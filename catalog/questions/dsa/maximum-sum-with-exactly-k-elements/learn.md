## Pattern

A greedy choice: take the best pick now, because it also sets up the best pick of the next round. Then one sum replaces the rounds.

## Key insight

A round raises one number by 1, so the most a round can score grows by at most 1 each time. Taking the largest number reaches that limit in every round, and the picks climb by one.

## Questions that lead there

1. Show `question`. If there were only one round, which number would you take?
2. You put back one more than it. Which number is the largest in the list now?
3. So which number would you take in the next round? Show `round-by-round`, then step through it.
4. After two rounds, how big can the biggest number in the list be, whatever you chose?
5. So could any other choices score more in the third round?
6. After the first round, do we need to search the list again?
7. Every round scores at least as much as the first. How many points is that in all? Show `one-sum` up to the blue boxes.
8. The rest is a climb: 0, then 1, then 2. How could you count it without adding row by row? Now step to the grey copy.
9. How many rows and columns does the orange and grey rectangle have for k rounds?

## Traps

- **Adding the k largest starting numbers.** Ask: "Can the number you put back be picked again?" Let them run `grow-trap`.
- **Multiplying the largest number by k.** Ask: "What does the second round score?" Let them run `same-max-trap`.
- **Starting the climb at 1.** Ask: "What does the first round add on top of the largest number?" Let them run `single-round`.
- **Halving k before multiplying.** Ask: "What is half of 3 in integer division?" Let them run `duplicates`.

## Prerequisites

- Finding the largest number in a list with one pass.
- Integer division.

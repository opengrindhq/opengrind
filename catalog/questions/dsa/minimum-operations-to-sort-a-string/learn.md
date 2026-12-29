## Pattern

Counting in blocks. The moves walk back through a sorted list one string at a time, so count what comes before the string without making the list.

## Key insight

Each move lands on the string just before this one in alphabetical order. So the number of moves is the number of different strings before `s`. At each place, count the unused smaller letters times the orders of the letters behind. Then divide by the orders of each group of equal letters.

## Questions that lead there

1. Show `question`. Which two letters does the first move swap, and what does it do to the end?
2. With no cleverness at all, how would you count the moves? Show `every-move` at its start, then step through it.
3. Where does each move land in the list? Why can't it jump over a string?
4. So how many moves does a string need, if you know its number in the list? How many could 20 different letters need?
5. Which strings come before `cbab` because of their first letter alone?
6. If all the letters were different, how many orders would the three letters behind the first have?
7. The two b's look the same. What does that do to the count? Show `counted-twice`, then step through it.
8. How many times was each string counted? What would it be with three equal letters?
9. Show `count-before`, then step through it. At the second letter, why do we still divide by 2?
10. We keep only remainders. Why can't we divide a remainder by 2, and what can we multiply by instead?

## Traps

- **Counting equal letters as different.** Ask: "If you swap the two b's, is it a new string?" Let them run `twin-pairs`: it gives 16, not 5.
- **Using the letter up before dividing.** Ask: "Can the b at this place still trade with the other b?" Let them run `twin-pairs`: it gives 8, not 5.
- **Counting kinds of smaller letter, not copies.** The division already takes care of copies, so each copy must be counted first. Let them run `late-pair`: it gives 4, not 8.
- **Dividing a remainder with plain division.** Small tests still pass, since nothing has wrapped yet. Let them run `long-random`: the answer is wrong once the factorials pass the modulus.
- **Counting the string itself.** Ask how many moves a sorted string needs. Let them run `example-3`: adding 1 gives 1, not 0.
- **Making every move.** Ask how many strings 3,000 letters can spell. Let them run `long-two-letters`: it never finishes.

## Prerequisites

- Comparing strings in alphabetical order.
- Factorials, as the number of orders of different letters.
- Remainders, and that sums and products can be reduced as you go.

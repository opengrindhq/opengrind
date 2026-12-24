## Pattern

Counting walks on a small graph. Keep one count for each place you can stand, and update all of them once per step.

## Key insight

The next digit depends only on the last one. So all that matters is how many numbers end on each digit. A digit's new count is the sum of the old counts of the digits one jump away.

## Questions that lead there

1. Show `question`. Where can the knight go from 4? Where can it go from 1, and from 5?
2. How would you list every number of length 2? What do you need to know about a number to make it one digit longer?
3. Which digits can come just before a 1?
4. Show `lists` and step through it. How does the row for 1 fill? What happens to the row for 5, and why?
5. At the last step, 3 numbers ended on 6 and 2 ended on 8. How many end on 1? Did you need to read the numbers to know that?
6. So what is the least you need to keep about the numbers of one length?
7. Show `jumps` and step through it. Which boxes add up to the count for 4? Which add up to the count for 1?
8. Why do the ten counts at the end add up to the answer, with nothing counted twice?
9. How many jumps does length `n` take? How much work is one jump?

## Traps

- **Making `n` jumps.** Ask: "How many jumps does a number of length 1 take?" Let them run `one-digit`.
- **Giving 5 a jump.** Ask: "From 5, where does an L land?" Let them run `five-digits`.
- **Writing new counts over old ones.** Ask: "When you work out 4, is the count for 0 still the old one?" Let them run `two-digits`.
- **Taking the wrong modulus.** Ask: "Which number does the statement say to use?" Let them run `mod-trap`.

## Prerequisites

- Loops over a list of lists.
- What a remainder is, and that you can take it after each addition.

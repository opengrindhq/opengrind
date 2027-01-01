## Pattern

Fix the start, grow the end, and keep running counts. Stop the walk as soon as no longer substring can count.

## Key insight

One more letter changes the counts by one small step, so nothing is read again. The consonant count never goes down, so once it passes `k`, every longer substring from that start fails too.

## Questions that lead there

1. Put up `question`. What two things must a substring have to count?
2. How would you check one substring? How would you check them all?
3. Put up `from-scratch` and step through it. In one row, what does each cell read that the cell before it already read?
4. If you already know the vowels and consonants of `aeiou`, what do you need to do for `aeioux`?
5. So what should you remember while the substring grows, and when do you reset it?
6. With `k` equal to 1, you reach a second consonant. Can a longer substring from this start still count?
7. Put up `extend` and step through it. What does a red cell mean, and why do the cells after it stay white?
8. In the first row, why is `aeiou` blue, not green? Why are there two green cells?
9. Start 6 meets no consonant too many. Why does it still find nothing?
10. How many letters does each walk read at most? What does that make for the whole word?

## Traps

- **Moving on after the first match.** Ask: "You found one that counts. The next letter is a vowel. Does the longer one count?" Let them run `repeated-vowels`.
- **Counting at least k.** Ask: "Does aeiouxb count when k is 1?" Let them run `at-least-trap`.
- **Forgetting the lower side.** All five vowels are in, but there are fewer than k consonants. Ask: "Does aeiou count when k is 2?" Let them run `example-1`.
- **Counting vowels, not different vowels.** Ask: "Does aaeei hold all five?" Let them run `repeated-vowels`.
- **Checking before the new letter is counted.** Ask: "When is the substring that ends at the last letter checked?" Let them run `exact-five`.

## Prerequisites

- Two nested loops over a string.
- A set, or five yes-or-no marks, for the vowels seen.

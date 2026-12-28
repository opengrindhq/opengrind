## Pattern

Dynamic programming with two running totals, one for each version of the current word.

## Key insight

Whether a word fits depends only on the version of the word just before it. So the whole past shrinks to two totals: the cheapest cost with this word kept, and the cheapest with it reversed.

## Questions that lead there

1. Show `question`. What may you do to a word, and what must be true of the list at the end?
2. When would you reverse a word? Show `keep-if-it-fits`, then step through it. Which word should have been reversed, and did anything look wrong there?
3. If you tried both versions of every word, how many combinations is that?
4. Say the words up to `rug` are settled. Which of them do you compare with `rug`?
5. How many versions can that word have? So what is the least you need to remember about everything before `rug`?
6. What are those two totals for the first word?
7. Show `two-totals`, then step through it. Before each step, ask which versions of the word before may stand in front, and which total to build on.
8. Both versions of `cat` get a total, 7 and 2. Which one would you keep if you could keep only one? What happens at `rug`?
9. Why is there no number for `art` kept? What would it mean if both last totals were like that?

## Traps

- **Keeping every word that fits.** Ask what the kept word does to the next one. Let them run `keep-first-trap`.
- **Comparing only with the word before as written.** Ask which versions of that word could be standing there. Let them run `mixed-order`.
- **Starting the reversed total at 0.** Ask what reversing the first word costs. Let them run `example-4`.
- **Demanding a strict rise.** Ask whether two equal words are in order. Let them run `same-words`.
- **Returning the huge starting value when nothing works.** Ask what the two totals look like when the last word can't be placed. Let them run `no-fit`.

## Prerequisites

- Comparing two words in dictionary order, and reversing a word.
- Keeping a running best while you walk a list.

## Pattern

Dynamic programming over a few states. Keep one count for each possible last letter, and update all five once per extra letter.

## Key insight

What may come next depends only on the last letter. So the strings of one length can be replaced by five counts. A vowel's new count is the sum of the old counts of the letters that may come just before it.

## Questions that lead there

1. Show `question`. What may come after i? What may come after u?
2. How would you count the strings of two letters with no cleverness at all? Show `every-pair`, then step through it.
3. How many strings would that try for three letters? And for ten?
4. You have an allowed string and want to add one letter. Which part of the string do you need to look at?
5. Which letters may come just before an a? Follow the arrows backwards in `question`.
6. Show `add-a` up to its first group. Which rows can take an a? Now show the blue rows.
7. How many strings of three letters end in a? Did you need to read the strings to know that? Show the last group.
8. So what is the least you need to keep about the strings of one length?
9. Show `five-counts`, then step through it. Which old counts add up to the new count for i? Why does every column use only old counts?
10. Why do the five counts at the end add up to the answer, with nothing counted twice?

## Traps

- **Writing over counts still being read.** Ask: "When you work out e, is the count for a still the old one?" Let them run `example-4`.
- **Adding n letters, not n - 1.** Ask: "How many letters do the strings have before the first step?" Let them run `length-one`.
- **Forgetting the last remainder.** Ask: "Each count is below the modulus. Is their sum?" Let them run `length-thirty-one`.
- **Adding in 32 bits.** Ask: "How big can a sum of three counts get before you take the remainder?" Let them run `length-sixty`.

## Prerequisites

- A loop that updates a few variables at once.
- What a remainder is, and that you can take it after each addition.

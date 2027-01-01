## Pattern

Running totals in a hash map: turn a condition on a substring into "the same key at both ends", then count earlier keys.

## Key insight

Equal counts mean the balance of vowels minus consonants is the same at both ends. The product is then the vowel count times itself, so it is a multiple of `k` exactly when the vowel count is a multiple of `root`, the smallest number whose square is a multiple of `k`. So the key is the balance and the vowel count modulo `root`.

## Questions that lead there

1. Show `question`. What two things must a substring pass? Does `at` pass both?
2. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings do 50,000 letters have?
4. Give a vowel plus one and a consonant minus one. What does a substring with equal counts add up to?
5. You keep that total from the front. What do you know when it has the same value at two points?
6. With equal counts, how can you write the product using only the number of vowels?
7. For `k = 8`, which vowel counts work? Let them try a few, then show `which-counts`.
8. How do you tell, from two running vowel counts, that the vowels between them are a multiple of 4?
9. What must be the same at both ends, then, and what do you store? Show `same-height`, then step through it.
10. At the orange points the height matches. Why doesn't the substring count?
11. What goes in the table before the first letter, and why?
12. What if we kept the vowel count modulo `k` instead? Show `modulo-k-trap`, then step through it.

## Traps

- **Keeping the vowel count modulo k.** Ask: "For k = 4, are two vowels and two consonants enough?" Let them run `square-k`, then show the picture of this mistake.
- **Checking only for equal counts.** Ask what the product of the pair "at" is. Let them run `example-1`.
- **Starting with an empty table.** Ask which earlier point a substring from the first letter needs. Let them run `two-letters`.
- **Storing the pair before looking it up.** Ask what a point that matches itself would count. Let them run `single-letter`.
- **Remembering only that a pair was seen.** Ask how many substrings end here when the pair came up twice before. Let them run `consonant-heavy`.

## Prerequisites

- Hash maps and counting with them.
- Running totals: the sum of a stretch is the total at its end minus the total before it.
- Remainders, and what it means for two numbers to leave the same one.

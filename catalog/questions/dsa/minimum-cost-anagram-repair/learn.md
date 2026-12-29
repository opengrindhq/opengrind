## Pattern

Compare two strings by how many of each letter they hold, then pair the leftovers greedily, cheapest pairs first.

## Key insight

A repair pairs each letter of s with one letter of t. Equal letters pair for free, and keeping them never hurts. No letter is then left in both words, so a leftover pair costs 1 when it joins a vowel and a consonant, and 2 otherwise. The cost is twice the leftovers, minus the pairs that join a vowel and a consonant.

## Questions that lead there

1. Show `question`. Which letters of planet could stay as they are, and why?
2. What if we compare the words place by place and pay wherever they differ? Show `in-place`, then step through it. Which charges were unfair?
3. In the end, what has each letter of s become? So what are we really choosing?
4. What are the three prices a pair can have? In which order would you make the pairs?
5. Show `cheapest-first`, then step through it. Why does p wait in the first round when it could pay 1 at once?
6. Suppose we replace a letter that both words have. How many replacements does that lead to, and how many would there be if we kept it?
7. Can a vowel of s and a consonant of s ever want the same partner in the second round?
8. How long do all those scans take for 100,000 letters? Did it ever matter which partner a letter found?
9. Which numbers would tell you how many pairs each round makes? Show `by-kind`, then step through it.
10. If 3 letters are left and 2 pairs join a vowel with a consonant, what is the cost?

## Traps

- **Charging place by place.** Ask whether an anagram cares where a letter sits. Let them run `swapped-pair-trap`.
- **Taking the cheapest partner at once, one letter at a time.** Ask what happens when a takes the n of novels before the n of planet gets its turn. Let them run `example-4`.
- **Pairing by kind before taking away the shared letters.** Ask what a vowel costs when the same vowel is in the other word. Let them run `already-anagram`.
- **Counting pairs in one direction only.** Ask whether a consonant can turn into a vowel for 1 too. Let them run `example-3` if they count only vowels turning into consonants, or `vowels-to-consonants` for the other way round.
- **Checking which letters are shared, not how many copies.** Ask how many copies of a can stay when s has five and t has one. Let them run `uneven-vowels`.

## Prerequisites

- Reading a string letter by letter, and keeping one count per letter.
- What an anagram is.
- Taking the smaller of two numbers to see how many pairs can form.

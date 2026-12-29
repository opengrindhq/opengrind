## Pattern

A greedy choice after sorting: count one shared budget, then pay the lowest costs first.

## Key insight

Swaps put any letter anywhere, so only two numbers matter. All the words share one pool of equal-letter pairs. A word of length L costs half of L in pairs, rounded down, so the shortest words are the cheapest.

## Questions that lead there

1. Show `question`. If any two letters can trade places, does it matter which word a letter starts in?
2. What must be true of the first and last letter of a palindrome? And of the next two inward? Show `costs` up to the mirrored boxes.
3. Which boxes have no mirror, and what can stand there? Show the middles.
4. So what does a word of a given length need, whatever its letters? Now show the pairs needed.
5. How many pairs do we have to spend? What does a letter with three copies give? Show `pool`, then step through it.
6. The pool is too small for all the words. Which words would you rather pay for, and why? Show `spend`, then step through it.
7. When one word costs too much, what do you know about every word after it?
8. Could some other group of words, one word larger, still fit?
9. We counted pairs but never built a word. Can the letters really be placed? Show `placed`.

## Traps

- **Taking the words in the order listed.** Ask: "What if the first word can't be paid for, but the next one is free?" Let them run `stop-too-early`.
- **Paying for the longest word first.** Ask: "Would you rather have one long palindrome or several short ones?" Let them run `shortest-word-first`.
- **Charging for the middle letter.** Ask what a word of one letter needs. Let them run `single-letters`.
- **Counting pairs inside each word only.** Ask whether two equal letters in different words can meet. Let them run `example-2`.
- **Calling a leftover copy a pair.** Ask how many pairs one copy of a letter makes. Let them run `example-3`.

## Prerequisites

- Counting how often each letter appears.
- Sorting a list of numbers.
- Knowing what a palindrome is.

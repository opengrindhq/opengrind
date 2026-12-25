## Pattern

Count which items come in pairs. Keep a set of the ones still waiting, and take each out when its partner arrives.

## Key insight

A palindrome is pairs of equal letters, plus at most one single letter in the middle. So the answer depends only on how many letters are left without a partner.

## Questions that lead there

1. Show `question`. Can you find an order of these letters that reads the same both ways?
2. Could the code try every order when there are 5,000 letters?
3. Show `partners`, the letters only. Which letter must equal the first one? Which must equal the second?
4. Show the pairs. Which place has no partner? Now show the middle.
5. How many letters without a partner can a palindrome hold? Can it hold none?
6. You read the letters one at a time. What do you need to remember to know which ones lack a partner?
7. Show `pair-off`, then step through it. Before each step, ask whether the letter starts to wait or finds its partner.
8. How many are waiting at the end, and what does that say about the answer?
9. Show `two-left`, then step through it. There is a pair here, so why is the answer false?

## Traps

- **Asking for exactly one letter left over.** Ask what is left when every letter has a partner. Let them run `even-pairs`.
- **Answering yes at the first repeated letter.** Ask what happens to the letters after it. Let them run `repeat-not-enough`.
- **Forgetting the empty string.** With no letters, nothing is left over. Both mistakes above also fail `empty-text`.
- **Never taking a letter out of the set.** Then it counts the different letters, not the ones without a partner. Let them run `example-1`.

## Prerequisites

- Using a set to add, remove and look up items.
- Reading a string one letter at a time.

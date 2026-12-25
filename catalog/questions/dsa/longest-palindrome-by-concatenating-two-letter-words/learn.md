## Pattern

Count the items, then match each count with its partner's count. At most one item left over can stand in the middle.

## Key insight

A word at the front needs its reverse at the back. So the pairs depend only on how many copies each word and its reverse have, and a word that is its own reverse pairs with its own copies. Only the single middle place takes a word without a partner, and that word must mirror itself.

## Questions that lead there

1. Show `question`. If the palindrome starts with "rt", what must it end with?
2. Show `mirrored-ends`, then step through it. What does each word at the front ask for at the back?
3. Which words can stand in the middle, and how many of them fit there?
4. How would you find each word's partner by hand, and what does that cost for 100,000 words?
5. Does it matter where a word stands in the list? What is the least you need to know about each word?
6. With two "rt" and one "tr", how many pairs? Which side decides?
7. With three "oo", how many pairs, and what is left?
8. Both "rt" and "tr" get a turn. How do you add their pairs only once? Show `pair-up`, then step through it.
9. "ee" is also left over at the end. Why can't it add two letters?

## Traps

- **Forgetting the middle word.** Ask: "What happens to a word that mirrors itself and has no partner left?" Let them run `center-trap`.
- **Filling the middle when nothing is left over.** Ask: "Which copy would stand there, if every copy is in a pair?" Let them run `center-always-trap`.
- **Adding two letters for every spare.** Ask: "How many words fit in the middle?" Let them run `many-leftovers`.
- **Pairing only identical words.** Ask: "Can "lm" and "ml" stand at the two ends of one palindrome?" Let them run `mirror-trap`.
- **Adding a pair at both of its words.** Ask whose turn already counted it. Let them run `long-chain`.

## Prerequisites

- Counting items with a hash map.
- Reversing a short string.
- Knowing what makes a string a palindrome.

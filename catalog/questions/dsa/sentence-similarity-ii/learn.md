## Pattern

Pairs that link things into groups, and many questions about whether two things are in the same group. Work out the groups once, then answer each question by comparing roots. The groups are kept with union-find.

## Key insight

Similarity carries along chains, so the pairs split the words into families. Two words are similar exactly when they are in the same family. The families never change between positions, so they are worked out once.

## Questions that lead there

1. Show `question`. Which positions are easy to decide? What makes the second one harder?
2. If a is similar to b, and b is similar to c, what does the statement say about a and c?
3. How would you check one position by following pairs? Show `search`, then step through it.
4. In `search`, when can you be sure that two words are not similar?
5. What does the search for the third position remember from the second? What does that cost with 1,000 positions?
6. Do the pairs change from one position to the next? What could you work out once?
7. If one word stood for each family, how would you check that two words are similar?
8. How could two whole families join by changing one thing? Show `join`, then step through its five pairs.
9. In `join`, when good and nice are read, which arrow is new? Which words does it move?
10. Why does the pair tasty and great add nothing?
11. Now step through the three positions of `join`. What is compared at each one?

## Traps

- **Looking for one pair that names both words.** Ask: "Happy is like glad, and glad is like pleased. What about happy and pleased?" Let them run `chain-of-two-pairs`.
- **Ignoring position.** Ask whether a partner somewhere else in the sentence is enough. Let them run `swapped-order`.
- **Pointing words at each other, not their roots.** Ask: "What happens to the arrow this word already had?" It is overwritten, so a link found earlier is lost. Let them run `overwritten-parent`.
- **Comparing parents, not roots.** Ask how far each word is from its root. Let them run `chain-of-four`.
- **Words that are in no pair.** If looking up either word finds nothing, two nothings look equal. Let them run `single-unrelated-word`.
- **Following a pair in one direction only.** Ask: "If the pair is written the other way round, are the words still similar?" Let them run `long-chain`.

## Prerequisites

- Hash tables from a word to a value.
- Following links from one item to another until they end.

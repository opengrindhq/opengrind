## Pattern

Items are linked in pairs, links chain, and the question is how many separate groups the links make. Compare every pair, and join the groups of each linked pair with union-find.

## Key insight

Both words hold the same letters. So they are friends exactly when they differ in no place or in two places, and one look at the pair settles it. Each pair of friends either joins two groups, which leaves one fewer, or finds both words already together, which changes nothing.

## Questions that lead there

1. Show `question`. The first and last words are not friends. Can they still be in one group?
2. Starting from one word, how could you find all its friends without looking at the other words first? Show `walk`, then step through it.
3. In `walk`, how was `badc` reached, and what does the number of walks tell you?
4. How many swaps does a word of 300 letters have? How many of them are likely to be in the list?
5. How many pairs are there among 300 words? How does that compare with the swaps?
6. Take two words from the list and count the places where they differ. What do none, two, and three or more each tell you? Why is it never one?
7. Start with every word in a group of its own. What does a pair of friends do to the number of groups? Show `join`, then step through it.
8. In `join`, words 1 and 3 are friends. Why is no arrow added, and why does the count stay the same?
9. Why does the arrow go from root to root, and not from word to word?

## Traps

- **Comparing only neighbours in the list.** Ask: "What if two friends sit far apart in the list?" Let them run `bridge-trio`.
- **Forgetting that identical words are friends.** Ask: "How many places do two copies of a word differ in?" Let them run `identical-pair`.
- **Taking one away for every pair of friends.** Ask what a pair does when both words are already together. Let them run `example-4`, which gives 1 this way.
- **Calling any even number of differing places friends.** Ask how many places one swap can change. Let them run `bridge-quad`.

## Prerequisites

- Comparing two strings letter by letter.
- Sets, for quick lookup.
- Following a chain of references until it stops.

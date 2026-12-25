## Pattern

A two-player game where each turn takes a few items from the front. Work out the lead at the end of the row first, then build it backwards, one starting pile at a time.

## Key insight

After a turn, the other player moves first on the rest. So a choice is worth its gain minus the other player's lead on what is left. That lead depends only on where the rest starts, so each pile needs working out only once.

## Questions that lead there

1. Show `question`. After Alice takes some piles, what is left, and who moves next?
2. Is it safe to take the biggest block? Show `biggest-block`, then step through it. What did Alice's three piles open up for Bob?
3. So what else must a turn be judged by? Is it easier to track two scores, or how far ahead the player to move finishes?
4. If the other player finishes ahead on the rest, does that help you or hurt you? How does it go into the sum?
5. Show `every-game` and step through it. At each step, what is the gain, and what is subtracted? What happens when the lead subtracted is below zero? What do the two orange places have in common?
6. Does it matter who took the earlier piles? Show `memo` and step through it. Why does nothing grow under an orange place, and why is that safe?
7. Which boxes does a lead read? So in which order could you fill them with no recursion? Show `from-the-end` and step through it.
8. At pile 1 of that picture every choice ends behind. Why is that good news for Alice? What does the first box say about who wins?

## Traps

- **Biggest block now.** Ask: "What can the other player reach after this?" Let them run `trap-greedy-gain`.
- **Adding the other player's lead.** Ask whether it helps or hurts the player to move. Let them run `example-3`.
- **No answer for level scores.** Ask what a lead of zero means. Let them run `trap-tie-as-alice`.
- **Starting the best at zero.** Every choice can end behind, and a pile must still be taken. Let them run `lone-debt`.
- **Taking piles past the end.** Near the end fewer than three are left. Let them run `lone-pile`.

## Prerequisites

- Recursion, and remembering answers in a memo.
- Filling a list from later entries back to earlier ones.
- Prefix sums, here taken from the end, for the total of a block.

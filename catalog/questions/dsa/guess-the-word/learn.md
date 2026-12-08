## Pattern

Narrow a set of possible answers with a query that returns a count, choosing each query to split the set as evenly as possible.

## Key insight

A reply is a count, so it can rule out many candidates at once. Picking the guess by its worst reply, not its best one, keeps the plan safe no matter what the secret is.

## Questions that lead there

1. If you guess a word and get 2 back, which other words are still possible? Is it only the ones with 2 in common with your guess?
2. Two guesses can have the same best case and very different worst cases. Which one would you rather make?
3. How many buckets do the possible replies fall into, and what is the largest one?
4. What happens if you always guess the first word left? Can it get unlucky?
5. When do you stop, and what does a reply of six mean?

## Traps

- **Guessing in list order.** Ask what the first guess tells you about the rest. Let them run `greedy-trap`.
- **Keeping at least the reply.** Ask whether words that match more than the reply can still be the secret, and whether the guessed word should stay. Let them run `secret-last` and watch the same guess repeat.
- **Single word.** Ask whether any guess is needed at all when there is one word. Let them run `one-word`.

## Prerequisites

- Counting how many positions two strings share.
- Choosing a greedy step by its worst case.

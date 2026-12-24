## Pattern

Counting what a test can show: give every bucket an ending of its own, and count how many endings there are.

## Key insight

With `rounds` rounds, one pig can end in `rounds + 1` ways: it dies in one of the rounds, or it lives through them all. So `p` pigs can end in `(rounds + 1)^p` ways together. The answer is the smallest `p` for which that is at least `buckets`.

## Questions that lead there

1. Show `question`. How many full rounds fit in the time?
2. Take one round and two pigs. Into how many piles can you sort the buckets by who drinks from them?
3. After the round, what do the pigs that died tell you? Who is left to search that pile, and with how many rounds? Show `piles`, then step through it.
4. Now follow a single pig through both rounds. What are all the different things that could happen to it?
5. How many buckets could that one pig tell apart by itself?
6. Add a second pig. How do its endings combine with the first one's? Show `plan`, then step through it.
7. In `plan`, say the poison were in bucket 1 instead. What would you see?
8. What does one more pig do to the number of buckets? Show `one-more-pig`, then step through it.
9. Suppose there are more buckets than endings. Why can no plan work, however clever?

## Traps

- **Dead or alive only.** Ask what else you would know about a pig that died. Let them run `counterexample-binary-log`: 16 buckets need 2 pigs, not 4.
- **Forgetting the pig that lives.** Counting only the rounds as endings asks for too many pigs. Let them run `three-rounds-cubic`.
- **Starting at one pig.** With one bucket there is nothing to test. Let them run `counterexample-single-pig-bug`.
- **Stopping one pig late.** When the endings exactly equal the buckets, that is enough. Let them run `just-at-power`.
- **Rounding down.** One bucket past what the pigs can tell apart needs another pig. Let them run `just-above-power`.
- **Counting a part of a round.** Ask what you would see if time ran out during a wait. Let them run `uneven-minutes`.

## Prerequisites

- Integer division and powers.
- Counting combinations by multiplying: 3 choices for one pig and 3 for another make 9.

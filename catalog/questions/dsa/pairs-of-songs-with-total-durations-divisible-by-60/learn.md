## Pattern

Count pairs by a key: tally the items you have seen so far by one value, and look up each new item's partner in the tally.

## Key insight

Only the leftover after dividing by 60 matters. Two songs pair up when their leftovers add to 60, or when both leftovers are 0. One tally per leftover answers each song's question with a single lookup.

## Questions that lead there

1. How many pairs are there for 60,000 songs if you check each one?
2. Does the exact length matter for a pair, or only something about it?
3. Which leftover does a song need from its partner?
4. What does a song with leftover 0 need from its partner?
5. Going through the songs in order, what do you need to know about the earlier ones?

## Traps

- **Pairing only songs with equal leftovers.** Ask: "Does a song leaving 20 pair with one leaving 40?" Let them run `same-leftover-trap`.
- **Forgetting that multiples of 60 pair with each other.** Let them run `zero-leftover-trap`.
- **Counting a song with itself.** Ask whether the tally should include the song being looked at. Let them run `thirty-repeats`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder, and what a leftover means.

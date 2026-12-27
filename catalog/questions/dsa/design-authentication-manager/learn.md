## Pattern

A queue of expiry times beside a dictionary. The queue says what may have run out, and the dictionary says what is still true.

## Key insight

Every life has the same length and calls come in time order, so no new expiry is earlier than the ones before it. Only the front can have run out. A renewal leaves an old entry behind, and the dictionary shows it is out of date.

## Questions that lead there

1. Show `question`. Each life lasts 5 seconds. How many tokens are valid at 5, at 6 and at 9?
2. How would you count with no cleverness at all? What must you remember for each token?
3. With a million tokens, how many does one count check? How many of those are close to running out?
4. A token is issued later than another. Which one runs out first, if nobody renews? Show `ends-in-order`, then step through it.
5. Does a renewal break that order? Why not?
6. So which entry do you check first, and when can you stop?
7. A renewed token now has two entries. How do you know the first one is out of date when it reaches the front?
8. What gives the count: the queue or the dictionary? Show `front-only`, then step through it.
9. In that run, why does the renewal of `bob` at 7 do nothing?
10. One count can take many entries off. How many times can each entry be taken off over the whole run?

## Traps

- **Still valid at the expiry time.** A token is gone at that moment, not one second later. Let them run `expiry-moment-trap`.
- **Bringing back a dead token.** If a renew does not clear the front first, the token is still in the dictionary. Let them run `renew-after-expiry-ignored`.
- **Trusting an old entry.** Removing the token whenever one of its entries comes off drops a renewed token. Let them run `renew-extends-expiry`.
- **Counting the queue.** A renewed token can have two entries there. Let them run `example-4` and look at the count at 5.

## Prerequisites

- A queue: add at the back, take from the front.
- A dictionary (hash map) from a key to a value.

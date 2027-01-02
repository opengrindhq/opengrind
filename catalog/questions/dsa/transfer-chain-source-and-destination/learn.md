## Pattern

Put the sender and the receiver of every transfer in two sets, then find the account that is in one set and missing from the other.

## Key insight

Every middle account is both a sender and a receiver. Only the start is missing from the receivers, and only the end is missing from the senders.

## Questions that lead there

1. Show `question`. Which account sends first here, and which receives last? How did you tell?
2. The list may be in any order. What would still be true of the start if these columns were shuffled?
3. Take an account in the middle of the chain. How many transfers is it in, and what does it do in each?
4. How would you check that no transfer reaches an account, with no cleverness at all? What does that cost for every account?
5. Each search reads the same accounts again. What could you keep, so that you read the transfers only once?
6. Show `two-sets`, then step through the first three steps. What does a white place mean while there are transfers left to read?
7. Step through the lookups of the senders. What does a cross prove, and what does a white place prove now?
8. Why are the receivers looked up too? Step through to the end.
9. Show `listed-order`, then step through it. Which transfer proves both accounts wrong, and how?

## Traps

- **Trusting the order of the list.** Ask: "Does the first transfer listed have to be the first in the chain?" Let them run `input-order-trap`.
- **Looking up too early.** Ask: "This sender isn't in the receivers yet. Could the transfer that reaches it come later?" Let them run `input-order-trap` with the lookup inside the reading loop, keeping the first sender that isn't in the receivers yet.
- **Treating account 0 as nothing.** Ask: "Can 0 be a real account here?" Let them run `zero-start-shuffled` with a test such as "if start".

## Prerequisites

- Reading pairs out of a list of lists.
- What a set is, and what one lookup in it costs.

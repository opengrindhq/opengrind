## Pattern

A sliding window over time, one for each user, kept in a deque: new times join the back and old ones leave from the front.

## Key insight

Time never goes back. Once a request is too old to count, it can never count again, so each user needs only the times still in the window.

## Questions that lead there

1. Show `question`. For user 1's request at 5, which of their requests count, with a window of 5 seconds?
2. Is the request at 0 one of them? Which words in the statement decide that?
3. How would you answer each request with no cleverness at all? Show `recount`, then step through it.
4. How many reads is that for 100,000 requests? Which of them were wasted?
5. The request at 0 is too old at second 5. Could it count again for a later request? Why not?
6. So what is worth keeping for each user? Which end do new times join, and which end do old ones leave?
7. Show `keep-recent`, then step through it. At second 9, both of user 2's old times leave. Why can we stop at the first one that still counts?
8. At second 11, user 1's window holds one request. Why is the answer still a refusal, and what must we remember to know it?
9. One request can drop many times. Why is the whole run still linear?

## Traps

- **Keeping a time that is exactly one window old.** Ask: "Is 0 greater than 10 − 10?" Let them run `window-edge-exact`, where the second request is wrongly refused.
- **Forgetting that a refusal is for good.** Clearing out old times makes the count small again. Let them run `sticky-trap`, where the request at 20 is wrongly allowed.
- **Counting in fixed blocks of time.** Ask whether 9 and 10 are far apart. Let them run `fixed-window-trap`, where the third request gets through.
- **One list for all users.** A busy user then uses up everyone's limit. Let them run `interleaved-users`, where user 1's second request is wrongly refused.
- **Checking the count before adding this request.** If the count leaves this request out, one too many gets through. Let them run `zero-user`, where the third request is wrongly allowed.

## Prerequisites

- A hash map from a key to a list, and a hash set.
- Adding at one end of a list and removing from the other in constant time.

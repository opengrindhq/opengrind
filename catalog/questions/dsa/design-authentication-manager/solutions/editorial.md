## Keep the expiry times in a queue

The count can drop when nothing is called. Tokens run out as time passes, and no call tells us when one does. A renewal makes it harder: the expiry time we wrote down for a token may no longer be true.

The simplest way is to keep each token's expiry time in a dictionary, a table that finds a token's entry in one step. To count, go through every token and compare its expiry with the current time. That is right, and fast enough for 2,000 calls. But each count takes O(n) time for `n` tokens, and most of them were nowhere near running out. We would like to look only at the ones that could have.

Two facts help. Every life lasts the same number of seconds, and no call comes earlier than the one before. So a life that starts later never ends sooner. The expiry times come to us already in order.

The picture below shows the tokens of the fourth example, up to its first renewal. A life lasts 5 seconds. Watch where each new bar ends.

<figure data-figure="ends-in-order"></figure>

So put each new expiry at the back of a row, and the soonest one is always at the front. Adding at the back and taking from the front is a queue. No sorting is needed.

Before a renew or a count, look at the front. While its expiry time has been reached, take it off. When the front is still in the future, stop: nothing behind it expires sooner.

A renewal leaves the token's old entry in the queue. Finding it there would be slow, so we let it wait. When it reaches the front, compare it with the dictionary:

- **The same expiry:** the token has run out. Remove it from the dictionary.
- **A later expiry in the dictionary:** the token was renewed. Throw away the old entry only.

The dictionary then holds exactly the valid tokens. A count is its size, and a token can be renewed only if it is there.

The picture below runs the whole example. Watch the crossed-out entry, and what the dictionary says about that token.

<figure data-figure="front-only"></figure>

### Why it's correct

Every valid token has an entry in the queue with its real expiry. That entry is taken off only when its time comes, and then the token leaves the dictionary too. The queue is in order, so once the front is in the future, no token behind it can have run out. An old entry never removes a token too soon. A renewal gives a later expiry, so the old one no longer matches the dictionary. A renewal in the same second gives the same expiry, and then both entries run out together.

Four near-misses break this:

- **Keeping a token at its expiry time.** Issue `a` at 1 with a life of 3, then count at 4. The answer is 0. Take the front off with `<=`, not `<`.
- **Renewing without clearing first.** Issue `a` at 1 with a life of 5, renew it at 6 and count at 7. It ran out at 6, so the answer is 0, not 1.
- **Letting an old entry remove its token.** Issue `a` at 1 with a life of 5, renew it at 4 and count at 8. The entry for 6 is out of date, so the answer is 1, not 0.
- **Counting the queue's entries.** In the fourth example, the count at 5 finds three entries but only two tokens.

### Cost

One call can take many entries off. But each issue or renewal adds one entry, and each entry is taken off at most once. So all the removals together cost no more than all the additions. Each call is O(1) on average over the whole run, which is called amortized O(1).

The space is O(n), where `n` counts the issues and renewals, because old entries wait in the queue. The JavaScript code moves an index past the front and leaves the used entries in the array.

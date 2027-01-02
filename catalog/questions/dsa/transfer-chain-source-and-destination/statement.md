You are given `transfers`, a list of pairs. Each pair `[A, B]` means that money moved from account `A` to account `B`.

Put in the right order, the transfers form one chain: each transfer leaves the account that the one before it reached, and every transfer is used exactly once. The list may give the transfers in any order.

Return `[start, end]`, where `start` is the account that sends first in the chain and `end` is the account that receives last.

<figure data-figure="question"></figure>

## Constraints

- `1 <= transfers.length <= 10^5`
- `0 <= transfers[i][0]`, `transfers[i][1] <= 10^9`
- Every account appears at most once in the chain.
- The transfers always form exactly one chain.

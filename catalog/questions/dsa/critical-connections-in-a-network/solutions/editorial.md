## Remove each link and test

For each link, leave it out and search the network from server 0. If some server is never reached, the link is critical. Otherwise it is not.

This is correct and easy to get right. But each link costs a full search of the network, so the total is O(m × (n + m)) time. At 100,000 servers and links that is far too slow, so the search has to be replaced.

## One depth-first pass

Walk the network depth-first from server 0. Give each server a number when the walk first reaches it, in the order it is reached. For each server, also keep a low value: the smallest number reachable from that server's subtree by going down the tree and then taking one link back up.

Look at a link from a server `u` to a child `v` that the walk entered. If `v`'s subtree can reach no number smaller than `u`'s own number, then nothing below `v` gets back above `u` except through this link. So the link is critical. The link back to the parent must be skipped when computing `v`'s low value, or it would always look like a way back.

Every server is visited once and every link is looked at twice. The time is O(n + m), and the space is O(n + m) for the network and the stack. The walk uses an explicit stack, so a line of 100,000 servers does not overflow.

## Walkthrough on the first example

The network is `[0,1], [1,2], [2,3], [3,1], [0,4]`. The walk starts at 0, which gets number 0.

| Server | Number | Low value | What happens |
|---|---|---|---|
| 0 | 0 | 0 | Starts the walk |
| 1 | 1 | 1 | Reached from 0 |
| 2 | 2 | 1 | Reached from 1; the low value falls to 1 through server 3 |
| 3 | 3 | 1 | Finds a link back to 1, so its low value is 1 |
| 4 | 4 | 4 | Reached from 0; nothing back above 0 |

Back at server 1, the low value is 1, which is greater than server 0's number 0, so `[0, 1]` is critical. Server 2's low value is 1, not greater than server 1's number 1, so the loop 1-2-3 is not critical. Server 4's low value is 4, greater than 0, so `[0, 4]` is critical.

The answer is `[[0, 1], [0, 4]]`, in any order.

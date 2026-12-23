## Pattern

One depth-first walk in which each server reports how far back up its part of the walk can get. A link is critical when the part below it has no other way back.

## Key insight

A link is critical exactly when it is in no loop. Number the servers in the order the walk reaches them, and keep for each the smallest number its part can get back to, its low. The link from a server down to a child is critical when the child's low is more than the server's number.

## Questions that lead there

1. Show `question`. Which links could you lose here, and what do they have in common?
2. How would you test one link with no cleverness at all? Show `cut-each`, then step through it. Before each step, ask which servers the search will miss.
3. Why is a search from server 0 alone enough to tell?
4. How much work is that for 100,000 servers and 100,000 links?
5. The purple links were safe to cut. What gives each of them a second way round?
6. Now walk the network once, going deeper first. You cross a link down to a new server. What would have to exist below for that link to be safe?
7. Suppose each server gets a number when it is first reached. What single number could a server report to say how far back up its part can get?
8. Show `one-walk`, then step through it. At each new server, ask what its low starts as. At each finished server, ask which two numbers to compare, and what they say about the link.
9. Server 1 finishes with a low equal to the number of server 0. Is link 0–1 critical? Why not?
10. Server 4 has a link to server 1. Why doesn't that count as a way back?

## Traps

- **Counting the link you came in on.** Ask: "A server can always go back the way it came. Does that prove there is a loop?" Let them run `tree-branch`.
- **Using >= instead of >.** Ask what it means when the low equals the number of the server above, and whether a ring has a critical link. Let them run `square-cycle`.
- **A walk that calls itself on a long line.** Ask how many calls are open at once on a line of 100,000 servers. Let them run `long-line`.

## Prerequisites

- Networks stored as a list of neighbours for each server.
- Depth-first search, with calls or with a stack.
- Keeping a minimum over the results from below.

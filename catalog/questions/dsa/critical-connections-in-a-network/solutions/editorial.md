## Remove each link and test

One link on its own tells you nothing. Whether it is critical depends on every other route in the network.

So test it directly. Take the link out and search from server 0 over the links that are left. If the search misses a server, the link was critical. Then put it back and try the next one.

The picture below does this on the fourth example, one link at each step.

<figure data-figure="cut-each"></figure>

Why is one starting server enough? If server 0 reaches every server, any two servers have a route through it. If it misses one, those two have no route.

But each link costs a search of the whole network. With `n` servers and `m` links, that is O(m × (n + m)) time. At 100,000 of each, it is about 20 billion steps, far too slow. The space is O(n + m).

## One depth-first pass

Look at the links that were safe to cut. Each was part of a loop, so there was a second way round. A link is critical exactly when it is in no loop. We can find that out for all the links in one walk.

Walk from server 0, always going deeper before trying the next link. Give each server a number when the walk first reaches it. The servers from 0 down to where you stand are the path, and a smaller number on the path means higher up.

When the walk crosses a link from `p` down to a new server `u`, ask one question. Can `u`, or anything reached from it, get back to `p` or higher without using that link?

To answer it, each server keeps a low value: the smallest number its part of the walk can get back to. It starts as the server's own number. It falls in two ways:

- The server has another link to a server higher on the path. Take that server's number, if it is smaller.
- A server below it is finished. Take that server's low, if it is smaller.

The picture below runs this on the same example. Watch each finished server: its low is compared with the number of the server above it.

<figure data-figure="one-walk"></figure>

### Why the comparison is right

Take a finished server `u`, entered from `p`. If its low is more than `p`'s number, nothing from `u` down has a link to `p` or higher. A depth-first walk never leaves a link between two separate branches: the first branch would have crossed it. So the link from `p` to `u` is the only way out, and it is critical. Such a link is called a bridge.

If the low is equal or smaller, some other link closes a loop through this one. Then it is not critical.

### Two traps

**Equal is not critical.** In the picture, server 1 finishes with low 0, and server 0 has number 0. The loop comes back to server 0 itself. Using `>=` would report link 0–1. In a ring of four servers, it reports a link when the answer is empty.

**The link you came in on is not a way back.** Every server has a link to the one above it. If that counted, no low could ever be more than the number above, and a tree of seven servers would show no critical links. The code skips the parent, which is safe because no two servers share two links.

### Cost

Each server is entered once, and each link is looked at from both ends. That is O(n + m) time. The lists of links and the values kept for each server take O(n + m) space. This is Tarjan's algorithm for finding bridges.

The code keeps its own stack instead of calling itself. A line of 100,000 servers would make 100,000 nested calls, which can overflow the call stack.

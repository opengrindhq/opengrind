## Distances first, then each server's last resend

One server can have many copies of its message on the links at once. The network is idle only when the last copy of the slowest server has come back.

We could play the clock: move every message one link each second, and check every server's patience. But take a line of 100,000 servers, each with patience 1. They send about 10 billion messages before the network goes idle. That is far too many to follow.

### Only the last send matters

Follow one server. Its message travels to the master and the reply travels back, so the round trip takes twice its distance. Messages never slow each other down, so every copy takes the same time. The last one sent is the last one back.

The picture below shows server 4 of the fourth example. Its round trip takes 6 seconds and its patience is 2. Watch what happens at second 6.

<figure data-figure="one-server"></figure>

So one server needs no clock, only two numbers:

- **The last send.** It is the last multiple of its patience strictly before the first reply lands. In whole-number division, that is `(round_trip - 1) // patience[i] * patience[i]`.
- **The last reply.** It lands one round trip after that send.

### Every distance in one pass

The round trip needs the smallest number of links between a server and the master. Start at the master with distance 0. Servers one link away get 1, their new neighbors get 2, and so on outward.

A queue keeps this order, because servers leave it in the order they joined. Take the front server and look at its neighbors, the servers one link away. A neighbor with no distance gets one more and joins the back. The picture below runs this. Watch server 3, which has two ways in.

<figure data-figure="walk"></figure>

The queue takes the nearest servers first. So the first distance a server gets is its shortest, and it never changes. This is called breadth-first search, or BFS.

### Take the latest reply

Now go through the servers once and work out each one's last reply. The network is idle from the second after the latest of them, because a reply still reaches a server at that second.

The picture below does this for every server. Watch the last two rows.

<figure data-figure="last-replies"></figure>

Server 5 is the farthest, but it sends only once. Server 4 is nearer and resends twice, so it finishes later. So checking only the farthest server is not enough.

### The second that breaks a near miss

A server does not send in the second its first reply lands. The `- 1` in the formula takes care of that. Without it, `round_trip // patience[i]` counts one send too many whenever the patience divides the round trip exactly. On the test `trap-boundary`, a line of three servers with patience 1, that gives 9. The answer is 8.

### Cost

Each server joins the queue once, and each link is looked at twice, once from each end. The last pass does constant work for each server. With `n` servers and `m` links, the time is O(n + m). The neighbor lists take O(n + m) space, and the queue and the distances take O(n).

## Try every limit in turn

Extra load can go left or right, and one server's extra can be split over several others. So there are far too many ways to move it to try them all.

Turn the question round. Pick a limit, the longest move we allow, and ask only whether all the extra load can move within it. The smallest limit that gets a yes is the answer.

One walk from left to right answers that. Keep two lines, each with the earliest server first: extra load still waiting for room, and spare room still waiting for load.

- An overloaded server uses the waiting room first. Whatever is left joins the line of extra load.
- A server with spare room takes load from the front of that line. Whatever room is left joins the line of spare room.
- Room that is now more than the limit away is dropped. If waiting load is that far away, the limit fails.

The picture below tests limits 0, 1 and 2 on the fourth example. Watch who goes first when server 2 offers its room.

<figure data-figure="sweep"></figure>

### Why the first in line goes first

Every server reaches equally far, so the earliest one in line runs out of reach first. At server 2, server 0 has no later chance, while server 1 can still use server 3. Suppose some plan serves server 1 there and server 0 later. Swap those two units, and both moves still fit the limit. So serving the front of the line never hurts.

The other order does hurt. If server 1 goes first in the fourth example, one unit of server 0 is stranded, and limit 2 looks impossible. That version returns 3, but the answer is 2. Always taking the choice that runs out soonest is a greedy rule.

### Cost

Within one walk, each server joins a line at most once and leaves it at most once, so a walk is O(n). There are up to `n` limits, which makes O(n²) time. The two lines take O(n) space. With 100,000 servers this is billions of steps, which is too slow.

## Binary search the limit, with the same sweep

Limits 0 and 1 failed, and limit 2 worked. We never had to try limit 3. The moves that fit limit 2 also fit limit 3, so it works too. The limits split once: every one below the answer fails, and every one from there on works.

So one test settles a whole side. Test the middle limit, `mid`.

- If it works, no longer limit can be the smallest. Move `hi` onto `mid`, which may be the answer.
- If it fails, every shorter limit fails too. Move `lo` to `mid + 1`.

Halving the choices like this is a binary search. The picture below runs it on the same servers. Watch how many limits each test crosses out.

<figure data-figure="halve"></figure>

Three tests in the picture settle all seven limits. The test itself is the same walk as before.

### Test the longest limit first

The search always ends on some limit, even when none of them works. So test `n - 1` before it starts. That limit lets any server reach any other, so if it fails there is too little spare room, and the answer is -1. On `capacities = [4, 4, 4, 4, 4]` and `loads = [7, 7, 7, 7, 1]`, skipping that test returns 4.

The lower end is 0, not 1. When no server is overloaded, limit 0 already works.

### Cost

The search needs about log n walks, plus the one at `n - 1`. That is at most 18 for 100,000 servers. Each walk is O(n), so the time is O(n log n). The extra load, the spare room and the two lines take O(n) space.

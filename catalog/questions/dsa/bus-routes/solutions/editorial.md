## Scan every bus each round

A bus can carry us past thousands of stops, and it still costs one ride. So we must count buses, not stops. The hard part is knowing which buses we can change to.

The simplest way works in rounds. In round 1, ride every bus that serves the source. In round 2, ride every bus that serves a stop reached in round 1. Keep going until a bus we ride serves the target. The round number is the number of rides.

The picture below runs this on the second example. Each step looks at one bus. Watch how few of those looks end in a ride.

<figure data-figure="rounds"></figure>

It is correct, because round `k` rides exactly the buses that need `k` rides. But every round goes through the whole list of buses. Let R be the number of buses and L the total length of all the routes. There can be R rounds, and each may read all L stops, so the time is O(R × L). With 500 buses and 100,000 stops, that is up to 50 million reads. The space is O(L) for the stops reached.

## Link buses by testing every pair

We don't need rounds if we remember, for each bus, how many rides it takes to board it. Two buses that share a stop are neighbours: from one, we can change to the other for one more ride.

So keep the boarded buses in a queue, a line where the first in is the first out. Take the front bus. If it serves the target, its ride count is the answer. If not, test it against every bus not boarded yet. Each one that shares a stop gets one more ride and joins the back.

The picture below runs this on the same example. Watch bus 2: it is tested twice before it is linked.

<figure data-figure="pairs"></figure>

Each bus is now taken once. But finding its neighbours still means testing it against the others, stop by stop. That is O(R × L) time again in the worst case. The space is O(L), for a set of stops per bus.

## Index buses by stop, then breadth-first search

The slow part is asking "which buses can I change to here?" The answer depends only on the stop, so work it out once. Build a hash map from each stop to the buses that serve it.

Now take a bus from the queue and walk along its stops. At a new stop, read its list, and put every bus not boarded yet in the queue with one more ride. Then the stop is used up. All its buses are boarded, so its list never has to be read again.

The picture below runs this on the first example. Watch the stops on the right get crossed out, one at a time.

<figure data-figure="by-stop"></figure>

Searching outward like this, everything one ride away before anything two rides away, is called breadth-first search, or BFS.

### Why the first answer is the fewest

A bus taken at `d` rides only adds buses at `d + 1`, and they go behind everything already waiting. So buses leave the queue in order of rides. When the bus we take serves the target, every bus with fewer rides was taken earlier, and none of them served it.

Order in the input means nothing. In the test `farther-bus-listed-first`, bus 0 serves the target but you can only be on it by your second ride. Bus 3 gets there in one.

### Two near misses

Several buses can serve the source, and all of them cost one ride. Starting with only the first fails on `dead-end-first`, where that bus leads nowhere.

The source can also be the target. Without a check at the start, `same-stop` gives 1, but standing still takes 0 rides.

### Cost

Building the map reads each stop of each route once. After that, each bus is walked at most once, and each stop's list is read at most once. Each of those adds up to L at most, so the time is O(L). The map, the used stops and the queue take O(L) space.

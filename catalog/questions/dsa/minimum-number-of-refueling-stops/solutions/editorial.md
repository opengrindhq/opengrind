## Try every set of stations, smallest first

At each station the car can stop or drive by. When it gets there, you don't know yet whether that fuel will be needed.

So start with no cleverness: try every set of stops. First no stops, then every single station, then every pair. The first set that gets the car to the target uses the fewest stops.

One number is enough to test a set. Call it `reach`: the furthest mile the car can get to. One liter lasts one mile, so `reach` is the starting fuel plus every liter taken on. The car gets to a station only if `reach` is at least that station's mile.

The picture below tries the sets on the fourth example. The blue stretch is `reach`.

<figure data-figure="every-set"></figure>

This is correct, but `n` stations have 2ⁿ sets, and testing one takes up to `n` steps. That is O(2ⁿ · n) time, far too slow for 500 stations. It needs O(n) space for the set in hand.

## Track the furthest point for each number of stops

Many of those sets have the same number of stops. Among them, only the one with the largest `reach` matters, because it can get everywhere the others can.

So keep one number for each count: `reach[j]` is the furthest mile the car can get to with `j` stops. Take the stations in road order. If `reach[j]` gets as far as the station, the car can stop there too. That gives a plan with `j + 1` stops and `amount` more miles.

Watch the boxes in the picture below. Orange is the count being tried, and blue is the count one stop above it.

<figure data-figure="furthest"></figure>

Walk the counts from high to low. From low to high, a station's fuel could go into `reach[1]`, and then be added again on top of it for `reach[2]`.

The answer is the smallest `j` whose `reach[j]` covers the target. There are `n` stations with up to `n` counts each, so this is O(n²) time and O(n) space. It is fast enough for 500 stations.

## Drive on until stuck, then take the biggest station passed

Look at the car when it is stuck: the next place is further than `reach`. It must have stopped somewhere on the way, and it had passed several stations. Which one should it have used?

<figure data-figure="which-station"></figure>

The biggest. Every choice costs one stop, and the biggest gets the car furthest. So we never decide at a station. We drive by, remember its fuel, and choose only when the car is stuck. In the real trip, the car took that fuel as it passed.

We need the biggest remembered number each time. A max-heap does that: a pile that always keeps its biggest item in front. Always taking the best option in hand like this is called a greedy approach.

<figure data-figure="when-stuck"></figure>

The target is handled as one last place, with no fuel. If the car is stuck and the heap is empty, no station can help, so return `-1`.

### Why it is correct

A stop is counted only when the car can't go on without one, so none is wasted. Each stop uses the biggest station in reach, so no plan with that many stops gets further. If even the furthest plan falls short, one more stop is needed.

### Two near misses

Using the oldest station passed can waste a stop on a small one. The picture below does that on the same road.

<figure data-figure="oldest"></figure>

The other slip is writing `reach <= pos` for stuck. A car that arrives with an empty tank has still arrived. On `target = 100`, `start_fuel = 10` and a station of 90 liters at mile 10, that slip returns `-1`. The answer is 1.

### Cost

Each station enters the heap once and leaves at most once. A heap step takes O(log n), so the total is O(n log n) time. The heap holds up to `n` stations, so it takes O(n) space.

In C++ and Java, keep `reach` in a 64-bit integer. A station can hold almost a billion liters, so three of them pass the 32-bit limit.

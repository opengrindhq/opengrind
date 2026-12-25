## Each truck drives to its last stop

Three trucks share one street, and their stops are mixed together. It looks as if we must plan the order they work in.

We don't. Only one truck works at a time, so the total is each truck's minutes added up, in any order. Those minutes are of two sorts: picking up bags and driving.

The bags are easy. Each one costs a minute, whichever truck takes it. So we only need to count them.

The driving is where time can be wasted. If every truck drove the whole street, some would pass houses with nothing left for them. A truck can stop at the last house with its kind. Every other bag of that kind is on the way there, so none is missed.

### Find the last houses

Walk along the houses once. Count the bags, and note the house number for each kind found there. A later house replaces an earlier one, so what remains at the end is the last house of each kind.

The picture below walks a street of four houses with no metal. Watch the two markers: each moves only when its own letter turns up.

<figure data-figure="last-houses"></figure>

### Add up the roads once

A truck that stops at house 2 drives the first two roads. One that stops at house 3 drives those same two and one more. We don't want to add the shared roads again for each truck.

So keep a running total of the roads, called a prefix sum. `drive[i]` is the number of minutes from house 0 to house `i`. Each entry is the one before it plus one road.

<figure data-figure="drive-times"></figure>

### Send the trucks

Start the total at the number of bags. For each kind that appears, add the drive to its last house. The picture below shows all the roads each truck could drive, and crosses out the ones it never needs.

<figure data-figure="truck-by-truck"></figure>

The metal truck shows why the code checks for -1. No house has metal, so `last` still holds -1 and the truck is never sent. Without the check, Python would read `drive[-1]`, the drive to the far end of the street. This example would then give 31 and not 22.

### Why no plan is faster

Every bag must be picked up, and that takes a minute each time. Each truck starts at house 0 and must reach the last house with its kind, so it can't avoid any road before that house. Our total holds exactly those minutes and nothing more.

The road before a truck's first stop counts too. On `garbage = ["G", "P"]` with `travel = [5]`, the paper truck picks up one bag but drives 5 minutes to reach it. The answer is 7.

### Cost

We read each letter once and each road once. A house has at most 10 bags, so this is O(n) time. The `drive` list has one entry for each house, so it takes O(n) space.

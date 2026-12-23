## Compare each car with every car in front

A fast car may catch a slow one, or the road may run out first. Speeds alone don't tell us which.

Arrival times do. Alone on the road, a car takes its distance to go divided by its speed. But it can't pass, so it never arrives before a car in front of it. The picture below follows two cars from the fourth example.

<figure data-figure="held-up"></figure>

So a car joins a fleet when some car in front would arrive at the same time or later. If none would, nothing ever holds the car up, and it starts a fleet.

The simplest way is to ask every car in front. The next picture does this for all five cars. A row stops as soon as it finds a car that holds this one up.

<figure data-figure="every-car-ahead"></figure>

This is correct, because every car in front that could matter is asked. But with 100,000 cars at the same speed, no row stops early, and that is 10 billion checks. This takes O(n²) time and O(1) space.

## Sort by position, and track the latest arrival

Look at the blockers in the grid. All three cars that join are held up by the same car, the one at mile 16. It arrives last of the cars in front, so it is the only one worth asking.

One number replaces the whole row: the latest arrival among the cars in front. To have it ready, sort the cars by position and walk from the front of the road to the back.

In the picture below, that number is the red line. Watch which columns rise above it. Those cars start a fleet, and each lifts the line to its own top. The rest join the fleet that set the line.

<figure data-figure="walk"></figure>

Two cars rise above the line, so the answer is 2.

### Why one number is enough

If a car's time is above the line, it is later than every car in front. It never catches any of them. If its time is on the line or under it, the car that set the line holds it up. It then arrives with that fleet, so the line is still the latest arrival.

Comparing with only the car just ahead is a near miss. The car at 4 takes 5 hours alone and the car ahead of it takes 3, so it seems to start a fleet. But that car is itself held up until hour 8. The code for this mistake returns 4 on this example. `nearest-raw-trap` catches it too.

### Compare without dividing

A time is a fraction, and a rounded fraction can hide a tie. So compare `d1 / s1 > d2 / s2` as `d1 × s2 > d2 × s1`, in integers. Each product can reach 10^12, so use 64-bit integers. The `hours` in the code is only there to read along with the picture.

### Cost

Sorting takes O(n log n) time. The walk does constant work for each car, so sorting decides the total: O(n log n). The sorted order holds one entry per car, which is O(n) space.

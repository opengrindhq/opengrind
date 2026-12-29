## Give each tank to the largest ratio

Only the largest ratio counts, but which battalion holds it changes each time we send a tank.

Every battalion needs one tank, so start there. Now each spare tank has to go somewhere. Most people send it to the battalion with the most soldiers. The picture below does that on the fourth example, with 7, 24, 10 and 4 soldiers and 8 tanks. Watch the red ratio.

<figure data-figure="most-soldiers"></figure>

The biggest battalion takes everything, and the 10 never comes down. The soldier count was the wrong thing to look at. What matters is the ratio, with the tanks already sent.

So give each spare tank to the battalion whose ratio is largest right now. Then divide its soldiers by its new number of tanks.

<figure data-figure="largest-ratio"></figure>

This misses nothing. While that battalion keeps its tanks, the largest ratio stays where it is. So any better sharing must give it another tank too, and no tank we send is wasted.

Finding the largest ratio reads all `N` battalions, once for each spare tank. That is O(N × M) time and O(N) space. With 1,000 battalions and 10,000 tanks, it is 9 million reads. That passes here, but the work grows with every tank added.

## Binary search on the target ratio

We can do without sending tanks one by one. Turn the question round. Pick a target ratio, and ask how many tanks it takes to keep every battalion at or below it.

One battalion answers that alone. With `s` soldiers and a target `mid`, it needs `ceil(s / mid)` tanks, where `ceil` rounds up. The picture below tries a target of 9.

<figure data-figure="one-guess"></figure>

Add up the tanks over all the battalions. If the total is at most `M`, the target can be done. Any tanks left over can go anywhere, because an extra tank only lowers a ratio.

A higher target never needs more tanks. So the targets split once: too low on the left, high enough on the right. The answer is where they meet, and one try settles a whole side of it.

Start with `lo` at 0 and `hi` at the largest soldier count, which one tank each can reach. Try the middle, `mid`.

- If `mid` can be done, so can every higher target. Move `hi` down to `mid`.
- If it can't, neither can any lower target. Move `lo` up to `mid`.

The picture below runs the first six rounds. Grey marks the targets ruled out. Watch the range close in on 7.

<figure data-figure="close-in"></figure>

The last row needs 1, 4, 2 and 1 tanks, the same split that sending them one by one gave. Halving a range of possible answers like this is called binary search on the answer.

### When to stop

A ratio can be a fraction, so `lo` and `hi` never have to meet. Stop when the range is too narrow to matter. After six rounds `hi` is 7.125, which is still 0.125 too high.

The first range is at most a million wide. About 40 halvings bring that under one millionth. The code always runs 100 rounds, which is more than enough and needs no stopping test.

### Why nothing is missed

`hi` always holds a target that can be done, and `lo` one that can't. So the answer stays between them in every round, and `hi` ends within the allowed error of it.

### A trap

Round the tank count up, never down. In `soldiers-first-trap`, the soldiers are 10 and 9 and there are 4 tanks. At a target of 4, the 10 needs three tanks and the 9 needs three. Rounding down counts two each, so 4 looks possible. The answer is 5.

### Cost

Each round reads the `N` battalions once. The number of rounds depends on the largest soldier count and the precision asked for, not on `M`. That is O(N log(max soldiers / precision)) time. Only a few numbers are kept, so space is O(1).

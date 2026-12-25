## Each round, take the largest one that fits

Every asteroid the planet destroys makes it bigger. So an asteroid that is too heavy now may be easy later, and the order decides everything. In example 4 the planet weighs 6 and the list starts with 14. Meeting them in the order given loses at once.

One fact makes this manageable: the planet never shrinks. An asteroid it can beat now, it can still beat later. So taking any asteroid that fits can't hurt.

That gives a simple plan. Each round, look at every asteroid left and take the largest one that fits. Stop when nothing fits, or when nothing is left.

The picture below runs it on example 4. Watch the blue band, which is the planet's mass, and the grid, which counts the looks.

<figure data-figure="largest-fit"></figure>

It is correct, but it looks at the same asteroids again and again. Five asteroids took 15 looks. With 100,000 of them it can be about 5 billion. That is O(n²) time, and O(n) space for the list of asteroids left.

## Sort the asteroids and go in order

Any asteroid that fits is a safe choice, so choose the one that is easiest to find and easiest to beat: the smallest one left. If we sort the list first, the smallest one left is always simply the next one.

Then each step has one question: is the planet at least as heavy as the next asteroid? If so, add its mass and move on. The picture below runs this on the same example. Compare its grid with the last one.

<figure data-figure="walk"></figure>

Five looks replace 15. Always taking the choice that is safe right now, and never undoing it, is called a **greedy** algorithm.

### Why it can stop at the first failure

What if the next asteroid is too heavy? The picture below uses the same asteroids with a planet that starts at 3.

<figure data-figure="stuck"></figure>

The planet reaches 13 and meets the 14. Everything after the 14 is at least as heavy, so nothing left can be beaten. Everything smaller is already absorbed, so there was no more mass to collect first. Any order must take on the 14 or the 30 with at most 13. So no order works, and the answer is `false`.

### The traps

- **Comparing with the starting mass.** With `mass = 5` and `asteroids = [4, 8]`, the 8 looks too heavy. But the planet is 9 after the 4, so the answer is `true`.
- **Trusting the total.** With `mass = 1` and `asteroids = [1, 100]`, all the masses add up to 102. But the planet is only 2 when it meets the 100, so the answer is `false`.
- **Asking for a strictly heavier planet.** Equal is enough. With `mass = 7` and `asteroids = [7]`, the answer is `true`.
- **A 32-bit total.** The planet can grow past 10 billion. In C++ and Java, keep its mass in a 64-bit integer.

### Cost

Sorting takes O(n log n) time. The walk after it looks at each asteroid once, which adds O(n). The sorted copy takes O(n) space.

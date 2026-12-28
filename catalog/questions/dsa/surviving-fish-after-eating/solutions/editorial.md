## Keep the last survivor

Each meal changes who stands next to whom. A fish that began beside a small neighbour may end up facing a big one.

So comparing each fish with the one before it at the start is not enough. The picture below tries that on `[5, 1, 2]`. Watch the second step: the 2 is compared with a fish that is already gone.

<figure data-figure="start-neighbour"></figure>

The simplest correct way is to act it out. Scan the row for a fish that can eat, remove its neighbour, and scan again. There can be `n - 1` meals, and each may need a scan of the whole row. That is O(n²) time. With 100,000 fish it means billions of steps.

**Walk from left to right, and only one fish can eat the next one: the last survivor.** The last survivor is the rightmost fish still alive among those already passed. Every fish between it and the next one has been eaten, so the two are face to face.

Compare them:

- If the last survivor is strictly bigger, it eats the next fish. It stays where it is and faces the one after.
- If not, the next fish stays. Count it, and make it the new last survivor.

The first fish has nothing to its left, so it always survives. The count starts at 1.

The picture below runs this on the fourth example. The blue shading reaches the size of the last survivor. Watch fish 2: it is bigger than fish 1, but fish 1 is gone and fish 0 eats it.

<figure data-figure="face-the-survivor"></figure>

### Why one size is enough

A new survivor is never smaller than the last one. So the sizes of the survivors never fall from left to right, and the last survivor is the biggest fish so far.

If that fish can't eat the next one, no earlier fish can either. The next fish is safe for good, because only fish to its left could ever eat it. If the last survivor is bigger, the next fish can't last: eating goes on while a bigger fish faces a smaller one. So the order of the meals doesn't change the answer.

Two more slips give a wrong count:

- **Letting equal fish eat.** Writing `>=` in place of `>` leaves one fish of `[2, 2]`. Both survive.
- **Letting a fish eat to its left.** On `[1, 8]` the 8 can't eat the 1. Both survive.

You could keep every survivor in a stack, a pile where only the top is looked at. Its sizes never fall, so it is called a monotonic stack. Here nothing ever leaves the pile, so its top and its height are all we need: `last` and `count`.

### Cost

Each fish is compared once, so this is O(n) time. We keep two numbers besides the position, so it is O(1) space.

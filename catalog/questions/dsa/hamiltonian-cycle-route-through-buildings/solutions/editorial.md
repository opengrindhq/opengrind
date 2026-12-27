## Try every order

Each road is easy to check, but a road that looks fine now can leave the truck stuck later. So we can't tell which building should come first.

The simplest way is to try every order of the buildings. The head goes at both ends. Then check the roads from left to right. If one is missing, that order fails.

The picture below does this on the fourth example, which has four buildings. Each row is one order. Blue is the part the truck can drive, and red is the first pair with no road between them.

<figure data-figure="every-order"></figure>

It is correct, because every route is one of these orders. But look at the six rows that visit 1 first. Each one drives to building 1 again and fails a little further on.

With 11 buildings there are 39,916,800 orders. Checking one takes up to `n` steps, so this is O((n-1)! × n) time and O(n) space. That is too slow when no route exists, because then every order is tried.

## Backtrack with a memory of failed states

Build the walk one road at a time instead. From where the truck stands, drive only to a building it hasn't visited. If there is none, undo the last road and try the next one. This is called backtracking. A missing road now rules out every order that needs it at once.

That alone still repeats work. Two walks can visit the same buildings in different orders and stop at the same place. The picture below shows such a pair.

<figure data-figure="same-state"></figure>

What happens next depends on two things only: which buildings are used, and where the truck stands. We call that pair a state. The order of the visits so far makes no difference. If a state failed once, it will always fail.

So write down each state that fails, and turn back at once if it comes up again. The code keeps the used buildings as the bits of one integer, called a bitmask, so a state is cheap to store and look up.

The picture below runs this on the same roads. In the tree, each path down from 0 is one walk. Watch the walk 0, 2, 1, 3. It meets a state that failed before, so the truck looks at no road from there.

<figure data-figure="walk"></figure>

### The road home

Visiting every building is not enough. The last one needs a road to the head. The picture below shows a version that forgets to ask.

<figure data-figure="no-road-home"></figure>

It returns a route whose last road doesn't exist. The right answer there is `[[-1]]`.

### Why nothing is missed

From each state we try every road to an unused building. We leave a state only when all of them have failed. A skipped state has already had that full search. So if a route exists, some walk reaches it.

A failed state needs both parts. Suppose we remembered only the building where the truck stood. In the fourth example, building 2 fails when it comes after 1. We would then refuse it straight from the head too, and report that no route exists.

### Cost

There are at most 2ⁿ sets of used points and `n` places to stand, so at most 2ⁿ × n states. Each state is searched once and looks at up to `n` roads. That is O(2ⁿ × n²) time and O(2ⁿ × n) space for the memory. The head is always used, so 12 points give at most 2¹¹ × 11 = 22,528 states, against almost 40 million orders.

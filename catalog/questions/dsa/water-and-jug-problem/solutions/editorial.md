## Search every jug state

A state is the pair of water levels (a, b), where 0 ≤ a ≤ x and 0 ≤ b ≤ y. From each state there are six moves: fill either jug, empty either jug, and pour one jug into the other until the receiver is full or the pourer is empty. A breadth-first search from the empty state visits every reachable state once, and it stops as soon as a + b equals the target. This is correct. After any move, one jug is empty or full, so at most 2 * (x + y + 2) states can ever be reached, and the search takes O(x + y) time and O(x + y) space. That is fast at these limits, but it hides why the answer works.

## Check the common factor and the total

Let g be the greatest common divisor of x and y. Every fill, empty and pour changes the water by a whole multiple of g, so every total the jugs hold is a multiple of g. The two jugs also never hold more than x + y together. The reverse also holds: any multiple of g up to x + y can be measured. So the answer is true exactly when the target is at most x + y and is a multiple of g. Euclid's method finds g in O(log(min(x, y))) time and O(1) space, so the check is quicker than the search, though both are fine here.

Walkthrough on example 1, x = 4, y = 9, target = 6. Euclid's method gives 9 mod 4 = 1, then 4 mod 1 = 0, so g = 1. The target 6 is at most 4 + 9 = 13, and 6 is a multiple of 1. The answer is true.

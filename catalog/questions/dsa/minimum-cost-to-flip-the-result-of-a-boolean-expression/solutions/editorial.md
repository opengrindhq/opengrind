## Carry two costs per part on a stack

A change deep inside the brackets may flip the whole expression, or do nothing at all. It depends on everything around it.

The direct way is to try every set of changes, smallest sets first, and evaluate each result. Every digit and operator is either changed or not. So an expression with `n` characters can have close to `2^n` versions. That is hopeless beyond a few dozen characters.

### Work out both costs for every part

Look at one operator and its two sides. The sides share no characters, so a change in one never affects the other. Each side can be worked out alone, and then only its costs matter.

So every part keeps three facts: its value now, the fewest changes that make it 0, and the fewest that make it 1. A digit is the smallest part. Keeping it costs 0 and changing it costs 1.

### Join two parts

The operator can stay, or become the other one for one change. That leaves two ways to make each value:

- **As an `&`:** to get 0, one side at 0 is enough, so take the cheaper one. To get 1, both sides must be 1, so add them up.
- **As an `|`:** to get 0, both sides must be 0. To get 1, one side at 1 is enough.

Add 1 to the way that changes the operator, then keep the cheaper way for each value. The picture below runs the second example, which has no brackets. In the table, watch the green cells: they are the costs that move down into the joined part.

<figure data-figure="join"></figure>

At the second `|`, the change is worth it. Making both sides 0 would cost 2. With an `&` instead, the 0 on the right is enough, so the cost is 1.

### Let an operator wait for its brackets

An operator can be applied once both its sides are finished parts. We read the string once and keep two stacks, lists where we add and take only at the top. One holds finished parts, the other holds operators and open brackets.

- **An operator arrives:** we go from left to right, so an operator already waiting in the same brackets is applied first. Then the new one waits.
- **A `)` arrives:** the operator still waiting inside, if there is one, is applied, and the `(` comes off. The whole bracket is one part now.
- **The string ends:** the last operator is applied.

The picture below runs the fourth example. The first `&` waits until the brackets have become one part.

<figure data-figure="waiting"></figure>

One part is left at the end. If its value is 1, the answer is its cost to become 0. Otherwise it is its cost to become 1.

### Why it is correct

Any set of changes either changes this operator or leaves it, and we count both. In each case, the values the two sides need are known. The sides are separate, so their fewest changes can be added. No cheaper way is left out, and every cost we keep can really be reached.

The easy mistake is to forget the change of operator. The picture below runs a version that never changes an `|` to make 0. On `0|(1|1)` it returns 2, but the answer is 1.

<figure data-figure="never-changed"></figure>

### Cost

Each character goes on a stack at most once, and each operator is applied once with a few additions. That is O(n) time. The stacks can hold most of the string when brackets are deep, so the space is O(n).

## Try every order

Every enemy hurts Bob until it dies, and he can hit only one at a time. Whoever goes first makes all the others wait, and waiting enemies deal damage too. So which one should fall first?

First, two facts about a single enemy. It needs `health / power` attacks, rounded up, because a last small piece of health still costs a full hit. And if it dies at second `t`, it has dealt `damage × t`.

Bob should also finish one enemy before starting the next. Say he switches between two. He could save up the hits on the enemy that dies later until the other is dead. The first would die sooner, and the second no later.

So only the order matters, and we can try them all. The picture below does this for the three enemies of the fourth example. Each coloured number is damage Bob takes. Each crossed-out number is damage he avoids.

<figure data-figure="every-order"></figure>

The best total is 53. Look at two rows that miss it. Order 0, 1, 2 kills the biggest hitter first and costs 57. Order 2, 1, 0 kills the quickest enemy first and costs 61. Neither damage nor the number of attacks is enough by itself.

With `n` enemies there are `n!` orders, and adding up one takes `n` steps. That is O(n! × n) time and O(n) space. Ten enemies already make 3.6 million orders, and the question allows 100,000 enemies. We need a rule that gives the order directly.

## Sort by attacks over damage

Take two enemies that are next to each other in some order, and swap them. Enemies before them die when they did before. Enemies after them do too, because the pair needs the same number of attacks either way. Only the pair's own waiting changes.

The picture below shows enemies 0 and 1 both ways round. Watch the blue cells. They are the damage one enemy deals while it waits for the other.

<figure data-figure="swap-two"></figure>

If enemy `a` goes first, `b` waits `attacks[a]` seconds and deals `attacks[a] × damage[b]`. If `b` goes first, the wait costs `attacks[b] × damage[a]`. So `a` should go first when `attacks[a] × damage[b]` is the smaller one. Divide both sides by the two damages, and that says `attacks[a] / damage[a]` is smaller than `attacks[b] / damage[b]`.

Now each enemy has one number of its own. Sort by it, smallest first, and walk the order once. A running count of seconds says when each enemy dies.

<figure data-figure="sorted-walk"></figure>

The three rows add 12, 35 and 6, which makes 53 again. This time only one order was added up.

### Why no other order is better

Take any order that isn't sorted this way. Somewhere in it, two neighbours stand with the larger ratio first. Swapping them makes the total smaller. Keep swapping, and the order ends up sorted, with a lower total than it began with. Two enemies with equal ratios can go either way, as in `equal-ratio-pair`. This kind of proof is called an exchange argument.

Sorting by attacks alone skips the damage. On `quickest-kill-trap`, it kills the weak enemy first while the other deals 10 a second. That order costs 31, and the best costs 23.

Compare the ratios without rounding them. In C++, Java and JavaScript the code multiplies across, as above. In Python, `Fraction` keeps each ratio exact. In C++ and Java, the total needs a 64-bit integer.

### Cost

Counting the attacks and walking the order each take O(n) time. The sort takes O(n log n), so that is the total. The attack counts and the order take O(n) space.

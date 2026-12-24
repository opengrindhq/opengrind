## Try every order of keys

You must pick up every key, but nobody tells you in which order. A lock may also block the way until its key is in hand.

Whatever route you take, it picks up the keys in some order. So try them all. Between two pickups you just want the shortest walk through the locks you can open so far. A plain search outwards from one cell finds it. Add up the walks of each order, and keep the smallest total.

The picture below walks one order on the fourth example, `Ab@aBcC`, then starts another that gets stuck. A stuck order is thrown out.

<figure data-figure="one-order"></figure>

Three keys have six orders. Three of them want `c` before `b` and get stuck at lock `B`. The other three cost 7, 5 and 7 steps, so the answer is 5.

Every possible route follows one of these orders, and can't beat its total. So the smallest total is the answer.

### Cost

With `k` keys there are `k!` orders, and each needs `k` searches over `m × n` cells. That is O(k! · k · m · n) time and O(m · n) space. Six keys give 720 orders and up to 4,320 searches. Most of them repeat a walk already done.

## Search over cell and keys held

One search could follow all the orders at once. **Breadth-first search** is the usual tool. Cells wait in a queue, a line where new cells join the back and the front one is taken next. Each step away costs 1, so cells are taken in order of their steps.

The usual version visits each cell once. The picture below tries that on the same example.

<figure data-figure="one-visit"></figure>

It fails because the route must come back over the start. The second visit is not a waste: this time you hold a key.

**The same cell with different keys is a different situation, because different locks open from there.** So visit pairs, not cells: where you are, and which keys you hold. Such a pair is called a state.

Picture one copy of the grid for each set of keys. A plain step stays in the same copy. Stepping on a new key moves you to the copy for the bigger set. In the picture below each copy is one row, since the grid has one row. Watch the start: it is reached in four copies.

<figure data-figure="key-rows"></figure>

The set of keys fits in one small number, a bit mask. Key `a` is worth 1, `b` is worth 2, `c` is worth 4, and so on. Holding `a` and `b` is 3. Picking up a key turns its bit on, and a lock opens when its bit is on. With `k` keys, the full set is `2^k - 1`.

### Why it's correct

Every step in the copies is a legal step in the grid, and every legal step is in the copies. Each costs 1, so states are reached in order of their steps. The first route to hold every key is therefore a shortest one. If the queue runs empty first, every state in reach has been tried, and the answer is -1.

Skipping a state seen before is safe. It has the same cell and the same keys, so it can do nothing the earlier visit can't.

### Traps

- Remembering how many keys are held is not enough. On `Ab@aBcC`, the start with `a` comes first. The start with `b` looks the same by count and is dropped. That search returns 7, but the answer is 5.
- Always walking to the nearest key can also lose. On test `trap-nearest-key`, keys `a` and `c` are both one step away. Taking `a` first costs 5 steps, and the best order costs 4.

### Cost

There are `m × n` cells and `2^k` key sets. Each state is taken at most once and looks at four neighbours. So time and space are both O(m · n · 2^k). A 30 by 30 grid with six keys has at most 57,600 states.

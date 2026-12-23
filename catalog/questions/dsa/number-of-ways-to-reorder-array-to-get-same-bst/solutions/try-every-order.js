// children[v] = [left child, right child]; 0 means no child.
function build(order) {
  const children = Array.from({ length: order.length + 1 }, () => [0, 0]);
  for (let i = 1; i < order.length; i++) {
    const v = order[i];
    let cur = order[0];
    for (;;) {
      const side = v < cur ? 0 : 1;
      if (children[cur][side] === 0) {
        children[cur][side] = v;
        break;
      }
      cur = children[cur][side];
    }
  }
  return children;
}

// Moves order on to the next one in dictionary order; false after the last.
function nextOrder(order) {
  let i = order.length - 2;
  while (i >= 0 && order[i] > order[i + 1]) i--;
  if (i < 0) return false;
  let j = order.length - 1;
  while (order[j] < order[i]) j--;
  [order[i], order[j]] = [order[j], order[i]];
  for (let lo = i + 1, hi = order.length - 1; lo < hi; lo++, hi--) {
    [order[lo], order[hi]] = [order[hi], order[lo]];
  }
  return true;
}

function numOfWays(nums) {
  const MOD = 1000000007;
  const target = build(nums);
  const order = [...nums].sort((x, y) => x - y);
  let count = 0;
  do {
    const tree = build(order);
    if (tree.every((sides, v) => sides[0] === target[v][0] && sides[1] === target[v][1])) count++;
  } while (nextOrder(order));
  return (count - 1) % MOD; // nums itself is one of the matches
}

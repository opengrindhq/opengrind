function countFenceWays(n, k) {
  if (n === 1) return k; // one post has no last two posts to compare
  const others = k - 1; // the colours that differ from the post before
  // Two posts. same: the last two match. diff: the last two differ. total: both together.
  let same = k, diff = k * others, total = k * k;
  for (let post = 3; post <= n; post++) {
    same = diff; // a match is allowed only after two posts that differ
    diff = total * others; // a different colour is always allowed
    total = same + diff;
  }
  return total;
}

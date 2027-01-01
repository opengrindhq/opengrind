function canReorderPieces(s, t, k) {
  const size = s.length / k;
  const pieces = [];
  for (let i = 0; i < s.length; i += size) pieces.push(s.slice(i, i + size));
  const used = pieces.map(() => false);
  const order = [];

  // Fills the next place of order with each unused piece in turn.
  function tryOrders() {
    if (order.length === pieces.length) {
      const joined = order.join("");
      return joined === t;
    }
    for (let p = 0; p < pieces.length; p++) {
      if (used[p]) continue;
      used[p] = true;
      order.push(pieces[p]);
      if (tryOrders()) return true;
      order.pop();
      used[p] = false;
    }
    return false;
  }

  return tryOrders();
}

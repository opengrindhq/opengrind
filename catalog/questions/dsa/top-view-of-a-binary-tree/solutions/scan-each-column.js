function topView(root) {
  const order = []; // [column, value] in level order
  const queue = [[root, 0]];
  let low = 0;
  let high = 0;
  for (let i = 0; i < queue.length; i++) {
    const [node, col] = queue[i];
    order.push([col, node.val]);
    low = Math.min(low, col);
    high = Math.max(high, col);
    if (node.left) queue.push([node.left, col - 1]);
    if (node.right) queue.push([node.right, col + 1]);
  }
  const result = [];
  for (let c = low; c <= high; c++) {
    // place counts the entries passed over before the first one in column c.
    for (let place = 0; place < order.length; place++) {
      if (order[place][0] === c) {
        result.push(order[place][1]);
        break;
      }
    }
  }
  return result;
}

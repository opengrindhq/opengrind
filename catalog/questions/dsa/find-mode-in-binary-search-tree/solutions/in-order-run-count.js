function findMode(root) {
  const modes = [];
  let best = 0;
  let count = 0;
  let prev = null;
  const pending = [];
  let node = root;
  while (pending.length > 0 || node !== null) {
    while (node !== null) {
      pending.push(node);
      node = node.left;
    }
    node = pending.pop();
    const value = node.val;
    if (prev !== null && value === prev) {
      count++;
    } else {
      prev = value;
      count = 1;
    }
    if (count > best) {
      best = count;
      modes.length = 0;
      modes.push(value);
    } else if (count === best) {
      modes.push(value);
    }
    node = node.right;
  }
  return modes;
}

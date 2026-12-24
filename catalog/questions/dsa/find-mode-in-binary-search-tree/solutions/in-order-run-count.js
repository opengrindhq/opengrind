function findMode(root) {
  const modes = [];
  let best = 0;
  let count = 0;
  let prev = null;
  let started = false;
  const pending = [];
  let node = root;
  while (pending.length > 0 || node !== null) {
    while (node !== null) {
      pending.push(node);
      node = node.left;
    }
    const current = pending.pop();
    const value = current.val;
    if (started && value === prev) {
      count++;
    } else {
      prev = value;
      count = 1;
      started = true;
    }
    if (count > best) {
      best = count;
      modes.length = 0;
      modes.push(value);
    } else if (count === best) {
      modes.push(value);
    }
    node = current.right;
  }
  return modes;
}

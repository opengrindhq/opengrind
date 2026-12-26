function countTriplets(head, x) {
  const values = [];
  for (let node = head; node; node = node.next) values.push(node.val);
  let count = 0;
  const n = values.length;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      for (let k = j + 1; k < n; k++) {
        if (values[i] + values[j] + values[k] === x) count++;
      }
    }
  }
  return count;
}

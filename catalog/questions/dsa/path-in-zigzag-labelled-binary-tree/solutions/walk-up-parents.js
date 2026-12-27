function pathInZigZagTree(label) {
  const path = [label];
  let node = label;
  while (node > 1) {
    const row = node.toString(2).length;
    // Row r runs from 2^(r-1) to 2^r - 1, so its two ends add up to 3 * 2^(r-1) - 1.
    const ends = (3 << (row - 1)) - 1;
    const endsAbove = (3 << (row - 2)) - 1;
    // The number this spot would have if every row ran left to right.
    const plain = row % 2 === 1 ? node : ends - node;
    const above = Math.floor(plain / 2);
    // The row above may run right to left, so turn the plain number back into a label.
    const parent = (row - 1) % 2 === 1 ? above : endsAbove - above;
    node = parent;
    path.push(node);
  }
  return path.reverse();
}

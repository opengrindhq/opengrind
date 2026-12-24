function mctFromLeafValues(arr) {
  // The leaves still waiting to be used up, largest at the bottom. The bottom entry is larger than any leaf.
  const stack = [Infinity];
  let total = 0;
  for (const leaf of arr) {
    while (stack[stack.length - 1] <= leaf) {
      // small is no larger than the leaf on either side of it, so it is used up now.
      const small = stack.pop();
      const partner = Math.min(stack[stack.length - 1], leaf);
      const cost = small * partner;
      total += cost;
    }
    stack.push(leaf);
  }
  // What is left falls from bottom to top, so the top one's only neighbour is the one under it.
  while (stack.length > 2) {
    const small = stack.pop();
    const partner = stack[stack.length - 1];
    const cost = small * partner;
    total += cost;
  }
  return total;
}

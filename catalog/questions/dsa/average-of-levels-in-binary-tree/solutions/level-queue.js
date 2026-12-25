function averageOfLevels(root) {
  const averages = [];
  // One whole level at a time: children go into a second list, never into this one.
  let level = [root];
  while (level.length > 0) {
    let total = 0;
    const next = [];
    for (const node of level) {
      total += node.val;
      if (node.left !== null) next.push(node.left);
      if (node.right !== null) next.push(node.right);
    }
    const average = total / level.length;
    averages.push(average);
    level = next;
  }
  return averages;
}

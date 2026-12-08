function maxOperations(nums, k) {
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  let operations = 0;
  for (const [x, countX] of counts) {
    const partner = k - x;
    if (x === partner) {
      operations += Math.floor(countX / 2);
    } else if (x < partner && counts.has(partner)) {
      operations += Math.min(countX, counts.get(partner));
    }
  }
  return operations;
}

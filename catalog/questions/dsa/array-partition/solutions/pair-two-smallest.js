function arrayPairSum(nums) {
  const remaining = [...nums];
  let total = 0;
  while (remaining.length > 0) {
    let first = 0;
    for (let i = 1; i < remaining.length; i++) {
      if (remaining[i] < remaining[first]) first = i;
    }
    const smallest = remaining.splice(first, 1)[0];
    let second = 0;
    for (let i = 1; i < remaining.length; i++) {
      if (remaining[i] < remaining[second]) second = i;
    }
    const partner = remaining.splice(second, 1)[0]; // lost: only smallest counts
    total += smallest;
  }
  return total;
}

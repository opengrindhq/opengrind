function maxOperations(nums, k) {
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  let operations = 0;
  for (const [x, countX] of counts) {
    const partner = k - x;
    const countPartner = counts.get(partner) || 0;
    let pairs = 0; // a pair is counted once, at the smaller value
    if (x === partner) {
      pairs = Math.floor(countX / 2); // each pair takes two copies
    } else if (x < partner) {
      pairs = Math.min(countX, countPartner);
    }
    operations += pairs;
  }
  return operations;
}

function sumOfPowers(nums, k) {
  const MOD = 1000000007;
  const group = [];
  let total = 0;

  function choose(start) {
    if (group.length === k) {
      const ordered = [...group].sort((x, y) => x - y);
      let power = Infinity;
      for (let i = 0; i < k - 1; i++) power = Math.min(power, ordered[i + 1] - ordered[i]);
      total = (total + power) % MOD;
      return;
    }
    for (let i = start; i < nums.length; i++) {
      group.push(nums[i]);
      choose(i + 1);
      group.pop();
    }
  }

  choose(0);
  return total;
}

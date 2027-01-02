function minimumIncrements(nums, target) {
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  let best = Infinity;
  const goal = new Array(nums.length).fill(1); // goal[i]: what nums[i] has to be a multiple of, so far

  const place = (done, moves) => {
    if (done === target.length) {
      best = Math.min(best, moves);
      return;
    }
    for (let i = 0; i < nums.length; i++) {
      const value = nums[i];
      const before = goal[i];
      // The smallest number that is a multiple of everything nums[i] has to serve.
      const shared = (before / gcd(before, target[done])) * target[done];
      const extra = ((shared - (value % shared)) % shared) - ((before - (value % before)) % before);
      const reached = moves + extra;
      goal[i] = shared;
      place(done + 1, reached);
      goal[i] = before;
    }
  };

  place(0, 0);
  return best;
}

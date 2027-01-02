function minChanges(nums, k) {
  const INF = 1000000000;
  const groups = [];
  const sizes = [];
  for (let j = 0; j < k; j++) {
    const cnt = new Map();
    let size = 0;
    for (let i = j; i < nums.length; i += k) {
      size++;
      cnt.set(nums[i], (cnt.get(nums[i]) || 0) + 1);
    }
    groups.push(cnt);
    sizes.push(size);
  }
  // later[j] is what groups j, j + 1, ... cost when each simply keeps its most common value.
  const later = new Array(k + 1).fill(0);
  for (let j = k - 1; j >= 0; j--) {
    later[j] = later[j + 1] + sizes[j] - Math.max(...groups[j].values());
  }

  function choose(j, made) {
    if (j === k) return made === 0 ? 0 : INF;
    const size = sizes[j];
    // A value the group doesn't hold can cancel any XOR, so the later groups are free to keep their most common value.
    let best = size + later[j + 1];
    for (const [v, c] of groups[j]) {
      const cost = size - c;
      const after = choose(j + 1, made ^ v);
      const total = cost + after;
      best = Math.min(best, total);
    }
    return best;
  }

  const result = choose(0, 0);
  return result;
}

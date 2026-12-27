function numSquarefulPerms(nums) {
  const n = nums.length;
  const order = new Array(n);
  const placed = new Array(n).fill(false);
  let total = 0;

  function isSquareful(row) {
    for (let at = 0; at + 1 < n; at++) {
      const s = row[at] + row[at + 1];
      const root = Math.round(Math.sqrt(s));
      if (root * root !== s) return false;
    }
    return true;
  }

  // The first `count` places of the order are filled. Try each number not placed yet in the next one.
  function place(count) {
    if (count === n) {
      const row = order.map((i) => nums[i]);
      const squareful = isSquareful(row);
      if (squareful) total++;
      return;
    }
    for (let i = 0; i < n; i++) {
      if (placed[i]) continue;
      placed[i] = true;
      order[count] = i;
      place(count + 1);
      placed[i] = false;
    }
  }

  place(0);
  let answer = total;
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  for (const c of counts.values()) {
    for (let f = 2; f <= c; f++) {
      answer /= f;
    }
  }
  return answer;
}

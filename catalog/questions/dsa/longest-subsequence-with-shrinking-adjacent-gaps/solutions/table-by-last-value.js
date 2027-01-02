/**
 * @param {number[]} nums
 * @return {number}
 */
function longestShrinkingSubsequence(nums) {
  let top = 0;
  for (const w of nums) top = Math.max(top, w);
  // best[v][g]: longest chain ending on value v that can take a next gap of g,
  // so its last gap is at least g. null: v not seen yet.
  const best = new Array(top + 1).fill(null);
  let answer = 1;
  for (const w of nums) {
    // exact[g]: longest chain ending at this pick whose last gap is exactly g.
    const exact = new Array(top + 1).fill(0);
    for (let v = 1; v <= top; v++) {
      if (best[v] === null) continue;
      const row = best[v];
      const gap = Math.abs(w - v);
      const length = row[gap] + 1;
      exact[gap] = Math.max(exact[gap], length);
    }
    const fresh = new Array(top + 1).fill(1); // this pick alone takes any gap
    // no gap is larger than top - 1
    for (let g = top - 1; g >= 0; g--) fresh[g] = Math.max(fresh[g + 1], exact[g]);
    if (best[w] === null) {
      best[w] = fresh;
    } else {
      for (let g = 0; g <= top; g++) best[w][g] = Math.max(best[w][g], fresh[g]);
    }
    const longest = best[w][0]; // every chain can take a gap of 0
    answer = Math.max(answer, longest);
  }
  return answer;
}

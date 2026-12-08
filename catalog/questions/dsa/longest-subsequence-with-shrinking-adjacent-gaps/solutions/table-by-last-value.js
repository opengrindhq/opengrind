/**
 * @param {number[]} nums
 * @return {number}
 */
function longestShrinkingSubsequence(nums) {
  const TOP = 300;
  const best = new Array(TOP + 1).fill(null); // null: value not seen yet
  let answer = 1;
  for (const w of nums) {
    const exact = new Array(TOP + 1).fill(0);
    for (let v = 1; v <= TOP; v++) {
      if (best[v] === null) continue;
      const g = Math.abs(w - v);
      exact[g] = Math.max(exact[g], best[v][g] + 1);
    }
    for (let g = 0; g <= TOP; g++) answer = Math.max(answer, exact[g]);
    const fresh = new Array(TOP + 1).fill(1);
    let running = 1;
    for (let g = TOP; g >= 0; g--) {
      running = Math.max(running, exact[g]);
      fresh[g] = running;
    }
    if (best[w] === null) {
      best[w] = fresh;
    } else {
      for (let g = 0; g <= TOP; g++) best[w][g] = Math.max(best[w][g], fresh[g]);
    }
  }
  return answer;
}

function findXSum(nums, k, x) {
  const answer = [];
  for (let start = 0; start + k <= nums.length; start++) {
    const window = nums.slice(start, start + k);
    const kept = [];
    let total = 0;
    for (let pick = 0; pick < x; pick++) {
      const copies = new Array(k).fill(0);
      let best = 0;
      let most = 0;
      for (let i = 0; i < k; i++) {
        if (kept.includes(window[i])) {
          continue;
        }
        for (const other of window) {
          if (other === window[i]) {
            copies[i]++;
          }
        }
        // More copies win; on a tie, the bigger value wins.
        if (copies[i] > most || (copies[i] === most && window[i] > best)) {
          best = window[i];
          most = copies[i];
        }
      }
      if (most === 0) {
        break; // every value is kept already
      }
      kept.push(best);
      total += best * most;
    }
    answer.push(total);
  }
  return answer;
}

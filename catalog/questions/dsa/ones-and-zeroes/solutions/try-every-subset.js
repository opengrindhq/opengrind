function findMaxForm(strs, m, n) {
  let best = 0;

  function search(i, zerosLeft, onesLeft, count) {
    if (i === strs.length) {
      best = Math.max(best, count);
      return;
    }
    // Leave this string out, or take it when it still fits both budgets.
    search(i + 1, zerosLeft, onesLeft, count);
    let zeros = 0;
    const s = strs[i];
    for (const c of s) {
      if (c === "0") zeros++;
    }
    const ones = s.length - zeros;
    if (zeros <= zerosLeft && ones <= onesLeft) {
      search(i + 1, zerosLeft - zeros, onesLeft - ones, count + 1);
    }
  }

  search(0, m, n, 0);
  return best;
}

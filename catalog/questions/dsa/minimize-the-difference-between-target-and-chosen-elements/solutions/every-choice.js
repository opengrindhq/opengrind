function minimizeTheDifference(mat, target) {
  // The smallest gap we can end with, when rows before r are used and add up to `total`.
  function pick(r, total) {
    if (r === mat.length) {
      const gap = Math.abs(target - total);
      return gap;
    }
    let best = Infinity;
    for (const value of mat[r]) {
      best = Math.min(best, pick(r + 1, total + value));
    }
    return best;
  }

  return pick(0, 0);
}

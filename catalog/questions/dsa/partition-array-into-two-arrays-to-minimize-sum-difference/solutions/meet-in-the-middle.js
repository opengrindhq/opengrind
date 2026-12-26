function minimumDifference(nums) {
  const total = nums.reduce((acc, x) => acc + x, 0);
  const half = nums.length >> 1;
  const left = sumsBySize(nums.slice(0, half));
  const right = sumsBySize(nums.slice(half));
  let best = null;
  for (let k = 0; k <= half; k++) {
    const partners = right[half - k];
    for (const a of left[k]) {
      const t = total - 2 * a;
      // The gap for a partner sum b is |t - 2b|, so the candidates sit around t / 2.
      const need = Math.ceil(t / 2);
      const i = lowerBound(partners, need);
      for (let j = i - 1; j <= i; j++) {
        if (j >= 0 && j < partners.length) {
          const gap = Math.abs(t - 2 * partners[j]);
          if (best === null || gap < best) best = gap;
        }
      }
    }
  }
  return best;
}

// groups[c] holds the sums of every subset of part that uses exactly c numbers, sorted.
function sumsBySize(part) {
  const m = part.length;
  const groups = Array.from({ length: m + 1 }, () => []);
  for (let mask = 0; mask < 1 << m; mask++) {
    let s = 0, size = 0;
    for (let i = 0; i < m; i++) {
      if ((mask >> i) & 1) {
        s += part[i];
        size++;
      }
    }
    groups[size].push(s);
  }
  for (const g of groups) g.sort((x, y) => x - y);
  return groups;
}

// First index whose value is at least need.
function lowerBound(xs, need) {
  let lo = 0, hi = xs.length;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (xs[mid] < need) lo = mid + 1;
    else hi = mid;
  }
  return lo;
}

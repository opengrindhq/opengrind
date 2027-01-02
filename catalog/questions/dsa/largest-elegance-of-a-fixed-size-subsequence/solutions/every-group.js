function findMaximumElegance(items, k) {
  // Try every group of k items and keep the best elegance. group holds their positions.
  const n = items.length;
  const group = Array.from({ length: k }, (_, i) => i);
  let best = 0;
  do {
    let profit = 0;
    const covered = new Set();
    for (const i of group) {
      profit += items[i][0];
      covered.add(items[i][1]);
    }
    const categories = covered.size;
    const elegance = profit + categories * categories;
    best = Math.max(best, elegance);
  } while (nextGroup(group, n));
  return best;
}

// Moves group on to the next choice of k positions, or returns false after the last one.
function nextGroup(group, n) {
  const k = group.length;
  let i = k - 1;
  while (i >= 0 && group[i] === n - k + i) i--;
  if (i < 0) return false;
  group[i]++;
  for (let j = i + 1; j < k; j++) group[j] = group[j - 1] + 1;
  return true;
}

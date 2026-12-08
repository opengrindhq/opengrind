function recoverArray(n, sums) {
  let current = [...sums].sort((a, b) => a - b);
  const answer = [];
  for (let step = 0; step < n; step++) {
    // The smallest gap between neighbouring sums is the size of one entry.
    const d = current[1] - current[0];
    const counts = new Map();
    for (const s of current) counts.set(s, (counts.get(s) || 0) + 1);
    const kept = [];
    const shifted = [];
    for (const s of current) {
      if ((counts.get(s) || 0) === 0) continue;
      counts.set(s, counts.get(s) - 1);
      counts.set(s + d, (counts.get(s + d) || 0) - 1);
      kept.push(s);
      shifted.push(s + d);
    }
    if (kept.includes(0)) {
      answer.push(d);
      current = kept;
    } else {
      answer.push(-d);
      current = shifted;
    }
  }
  return answer;
}

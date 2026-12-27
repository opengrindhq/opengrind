function recoverArray(n, sums) {
  let current = [...sums].sort((a, b) => a - b);
  const answer = [];
  for (let step = 0; step < n; step++) {
    // The two smallest sums differ by the size of one entry.
    const gap = current[1] - current[0];
    const counts = new Map(); // copies of each sum that have no partner yet
    for (const s of current) counts.set(s, (counts.get(s) || 0) + 1);
    const smaller = [];
    const larger = [];
    for (const s of current) {
      if ((counts.get(s) || 0) === 0) continue; // already the partner of a smaller sum
      const partner = s + gap;
      counts.set(s, counts.get(s) - 1);
      counts.set(partner, (counts.get(partner) || 0) - 1);
      smaller.push(s);
      larger.push(partner);
    }
    // The half that holds 0, the empty subset's sum, leaves the entry out.
    if (smaller.includes(0)) {
      answer.push(gap);
      current = smaller;
    } else {
      answer.push(-gap);
      current = larger;
    }
  }
  return answer;
}

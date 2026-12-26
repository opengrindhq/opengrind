function answerQueries(nums, queries) {
  const ordered = [...nums].sort((a, b) => a - b);
  const totals = []; // totals[i] adds up the i + 1 smallest numbers
  let total = 0;
  for (const x of ordered) {
    total += x;
    totals.push(total);
  }

  const lengths = [];
  for (const limit of queries) {
    // lo numbers surely fit, and more than hi surely don't.
    let lo = 0, hi = totals.length;
    while (lo < hi) {
      const mid = Math.floor((lo + hi) / 2);
      const count = mid + 1;
      if (totals[mid] <= limit) lo = count;
      else hi = mid;
    }
    lengths.push(lo);
  }
  return lengths;
}

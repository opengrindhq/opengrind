function answerQueries(nums, queries) {
  const ordered = [...nums].sort((a, b) => a - b);
  const lengths = [];
  for (const limit of queries) {
    let total = 0;
    let count = 0;
    for (const x of ordered) {
      const nextTotal = total + x;
      if (nextTotal <= limit) {
        total = nextTotal;
        count++;
      } else {
        break; // every number after x is at least as large, so none of them fits
      }
    }
    lengths.push(count);
  }
  return lengths;
}

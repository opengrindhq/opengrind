function maxHappyGroups(batchSize, groups) {
  const b = batchSize;
  const left = new Array(b).fill(0);
  for (const g of groups) {
    const over = g % b;
    left[over]++;
  }
  // Groups that fill whole batches are happy when served first, and they leave the next batch fresh.
  const happy = left[0];
  left[0] = 0;
  const memo = new Map();

  function best(left, served) {
    // The counts alone fix `served`, so they are a complete key.
    let key = 0;
    for (let s = 0; s < b; s++) key = key * 31 + left[s];
    if (memo.has(key)) return memo.get(key);
    let result = 0;
    for (let size = 1; size < b; size++) {
      if (left[size] > 0) {
        const rest = left.slice();
        rest[size]--;
        const gain = served === 0 ? 1 : 0;
        const after = (served + size) % b;
        const ahead = best(rest, after);
        const total = gain + ahead;
        result = Math.max(result, total);
      }
    }
    memo.set(key, result);
    return result;
  }

  const answer = happy + best(left, 0);
  return answer;
}

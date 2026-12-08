function maxHappyGroups(batchSize, groups) {
  const b = batchSize;
  const left = new Array(b).fill(0);
  for (const g of groups) left[g % b]++;
  const happy = left[0];
  left[0] = 0;
  const memo = new Map();

  function best(served) {
    let key = 0;
    for (let s = 0; s < b; s++) key = key * 31 + left[s];
    if (memo.has(key)) return memo.get(key);
    let result = 0;
    for (let size = 1; size < b; size++) {
      if (left[size] > 0) {
        left[size]--;
        const gain = served === 0 ? 1 : 0;
        result = Math.max(result, gain + best((served + size) % b));
        left[size]++;
      }
    }
    memo.set(key, result);
    return result;
  }

  return happy + best(0);
}

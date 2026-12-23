/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximizeXor(nums, queries) {
  const BITS = 30;  // every value is below 2^30
  const values = [...nums].sort((a, b) => a - b);
  const order = queries.map((_, i) => i).sort((a, b) => queries[a][1] - queries[b][1]);
  // Children of node t are at 2t (bit 0) and 2t + 1 (bit 1); 0 means no child.
  const child = new Int32Array(2 * (values.length * BITS + 2));
  let nodes = 1, added = 0;
  const answer = new Array(queries.length).fill(-1);
  for (const qi of order) {
    const [x, limit] = queries[qi];
    while (added < values.length && values[added] <= limit) {
      const v = values[added++];
      let t = 1;
      for (let b = BITS - 1; b >= 0; b--) {
        const k = 2 * t + ((v >> b) & 1);
        if (child[k] === 0) child[k] = ++nodes;
        t = child[k];
      }
    }
    if (added === 0) continue;
    let t = 1, best = 0;
    for (let b = BITS - 1; b >= 0; b--) {
      const want = ((x >> b) & 1) ^ 1;
      const opposite = child[2 * t + want];
      const same = child[2 * t + (want ^ 1)];
      if (opposite !== 0) {
        t = opposite;
        best |= 1 << b;  // this bit of the XOR is a 1
      } else {
        t = same;
      }
    }
    answer[qi] = best;
  }
  return answer;
}

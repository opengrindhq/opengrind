function beautifulNumbers(l, r) {
  // A key packs the product and the sum as product * 100 + sum; the sum is at most 81.
  const countUpto = (x) => {
    const digits = String(x).split("").map(Number);
    let freeCounts = new Map();
    let ts = 0;
    let tp = 1;
    for (const bound of digits) {
      const nxt = new Map();
      const add = (key, c) => nxt.set(key, (nxt.get(key) || 0) + c);
      for (const [key, c] of freeCounts) {
        const s = key % 100;
        const p = Math.floor(key / 100);
        for (let d = 0; d < 10; d++) {
          add(s === 0 && d === 0 ? 100 : p * d * 100 + (s + d), c);
        }
      }
      for (let d = 0; d < bound; d++) {
        add(ts === 0 && d === 0 ? 100 : tp * d * 100 + (ts + d), 1);
      }
      if (ts !== 0 || bound !== 0) {
        ts += bound;
        tp *= bound;
      }
      freeCounts = nxt;
    }
    let total = ts > 0 && tp % ts === 0 ? 1 : 0;
    for (const [key, c] of freeCounts) {
      const s = key % 100;
      const p = Math.floor(key / 100);
      if (s > 0 && p % s === 0) total += c;
    }
    return total;
  };
  return countUpto(r) - countUpto(l - 1);
}

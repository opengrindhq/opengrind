function beautifulNumbers(l, r) {
  // A key packs the product and the sum as product * 100 + sum; the sum is at most 81.
  const countUpto = (x) => {
    const digits = String(x).split("").map(Number);
    // How many starts are already below x, for each (digit sum, digit product). Sum 0 means no nonzero digit yet.
    let below = new Map();
    let ownSum = 0; // the digits of x itself so far
    let ownProduct = 1;
    for (const bound of digits) {
      // A start below x can take any next digit. The digits of x itself drop below x only with a smaller one.
      const starts = [...below].map(([key, n]) => [key % 100, Math.floor(key / 100), n, 10]);
      starts.push([ownSum, ownProduct, 1, bound]);
      below = new Map();
      for (const [s, p, n, top] of starts) {
        for (let d = 0; d < top; d++) {
          const key = s === 0 && d === 0 ? 100 : p * d * 100 + (s + d);
          below.set(key, (below.get(key) || 0) + n);
        }
      }
      if (ownSum !== 0 || bound !== 0) {
        ownSum += bound;
        ownProduct *= bound;
      }
    }
    let total = ownSum > 0 && ownProduct % ownSum === 0 ? 1 : 0;
    for (const [key, n] of below) {
      const s = key % 100;
      const p = Math.floor(key / 100);
      if (s > 0 && p % s === 0) total += n;
    }
    return total;
  };
  const upToR = countUpto(r);
  const belowL = countUpto(l - 1);
  return upToR - belowL;
}

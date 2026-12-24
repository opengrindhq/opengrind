function diffWaysToCompute(expression) {
  // The answer for each piece, keyed by where the piece starts and ends in the expression.
  const memo = new Map();
  const ways = (lo, hi) => {
    const key = `${lo},${hi}`;
    if (memo.has(key)) return memo.get(key);
    const piece = expression.slice(lo, hi);
    const results = [];
    if (/^\d+$/.test(piece)) {
      results.push(Number(piece));
    } else {
      for (let i = lo; i < hi; i++) {
        const ch = expression[i];
        if (ch !== "+" && ch !== "-" && ch !== "*") continue;
        const lefts = ways(lo, i);
        const rights = ways(i + 1, hi);
        for (const a of lefts) {
          for (const b of rights) {
            const value = ch === "+" ? a + b : ch === "-" ? a - b : a * b;
            results.push(value);
          }
        }
      }
    }
    memo.set(key, results);
    return results;
  };
  return ways(0, expression.length);
}

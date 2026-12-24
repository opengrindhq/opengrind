function diffWaysToCompute(expression) {
  if (/^\d+$/.test(expression)) return [Number(expression)];
  const results = [];
  for (let i = 0; i < expression.length; i++) {
    const ch = expression[i];
    if (ch !== "+" && ch !== "-" && ch !== "*") continue;
    // The operator at i is the last one performed, so both sides are worked out on their own.
    const lefts = diffWaysToCompute(expression.slice(0, i));
    const rights = diffWaysToCompute(expression.slice(i + 1));
    for (const a of lefts) {
      for (const b of rights) {
        const value = ch === "+" ? a + b : ch === "-" ? a - b : a * b;
        results.push(value);
      }
    }
  }
  return results;
}

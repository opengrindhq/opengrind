function largestInteger(num) {
  const digits = String(num).split("").map(Number);
  const evens = digits.filter((d) => d % 2 === 0).sort((a, b) => b - a);
  const odds = digits.filter((d) => d % 2 === 1).sort((a, b) => b - a);
  let result = 0;
  for (const d of digits) {
    const pick = d % 2 === 0 ? evens.shift() : odds.shift();
    result = result * 10 + pick;
  }
  return result;
}

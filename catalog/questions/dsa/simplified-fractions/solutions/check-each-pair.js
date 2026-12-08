function simplifiedFractions(n) {
  const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
  const result = [];
  for (let denominator = 2; denominator <= n; denominator++) {
    for (let numerator = 1; numerator < denominator; numerator++) {
      if (gcd(numerator, denominator) === 1) {
        result.push(`${numerator}/${denominator}`);
      }
    }
  }
  return result;
}

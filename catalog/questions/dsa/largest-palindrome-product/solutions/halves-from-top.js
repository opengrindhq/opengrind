// Products of 8-digit numbers pass 2^53, so the arithmetic uses BigInt.
function largestPalindrome(n) {
  if (n === 1) return 9; // one-digit factors give products up to 81, and 9 is the largest palindrome among them
  const hi = 10 ** n - 1;
  const lo = 10 ** (n - 1);
  const hiBig = BigInt(hi);
  for (let half = hi; half >= lo; half--) {
    const s = String(half);
    const p = BigInt(s + [...s].reverse().join(''));
    // One less than the square root, so rounding can never skip a factor.
    const root = BigInt(Math.floor(Math.sqrt(Number(p)))) - 1n;
    const ceiling = (p + hiBig - 1n) / hiBig;
    const low = root > ceiling ? root : ceiling;
    for (let d = hiBig; d >= low; d--) {
      if (p % d === 0n) return Number(p % 1337n);
    }
  }
  return -1;
}

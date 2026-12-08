function maxDifference(s) {
  const count = new Array(26).fill(0);
  for (const ch of s) count[ch.charCodeAt(0) - 97] += 1;
  let mostOdd = -Infinity;
  let fewestEven = Infinity;
  for (const c of count) {
    if (c === 0) continue;
    if (c % 2 === 1) mostOdd = Math.max(mostOdd, c);
    else fewestEven = Math.min(fewestEven, c);
  }
  return mostOdd - fewestEven;
}

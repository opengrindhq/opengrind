function secondHighest(s) {
  let largest = -1;
  let second = -1;
  for (const ch of s) {
    if (ch < '0' || ch > '9') {
      continue;
    }
    const d = Number(ch);
    if (d > largest) {
      second = largest;
      largest = d;
    } else if (d < largest && d > second) {
      second = d;
    }
  }
  return second;
}

function removeKdigits(num, k) {
  const kept = [];
  for (const digit of num) {
    while (k > 0 && kept.length > 0 && kept[kept.length - 1] > digit) {
      kept.pop();
      k--;
    }
    kept.push(digit);
  }
  const keep = kept.length - k;
  let start = 0;
  while (start < keep && kept[start] === "0") start++;
  const smallest = kept.slice(start, keep).join("");
  return smallest || "0";
}

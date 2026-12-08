function removeKdigits(num, k) {
  const kept = [];
  for (const digit of num) {
    while (k > 0 && kept.length > 0 && kept[kept.length - 1] > digit) {
      kept.pop();
      k--;
    }
    kept.push(digit);
  }
  kept.length -= k;
  let start = 0;
  while (start < kept.length && kept[start] === "0") start++;
  return start === kept.length ? "0" : kept.slice(start).join("");
}

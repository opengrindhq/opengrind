function removeKdigits(num, k) {
  for (let round = 0; round < k; round++) {
    let i = 0;
    while (i + 1 < num.length && num[i] <= num[i + 1]) i++;
    num = num.slice(0, i) + num.slice(i + 1);
  }
  let start = 0;
  while (start < num.length && num[start] === "0") start++;
  return num.slice(start) || "0";
}

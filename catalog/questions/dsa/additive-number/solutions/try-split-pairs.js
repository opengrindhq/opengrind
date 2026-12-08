function isAdditiveNumber(num) {
  const n = num.length;
  for (let firstLen = 1; firstLen < n; firstLen++) {
    if (num[0] === "0" && firstLen > 1) break;
    for (let secondLen = 1; firstLen + secondLen < n; secondLen++) {
      if (num[firstLen] === "0" && secondLen > 1) break;
      let x = BigInt(num.slice(0, firstLen));
      let y = BigInt(num.slice(firstLen, firstLen + secondLen));
      let pos = firstLen + secondLen;
      let matched = false;
      while (pos < n) {
        const sum = x + y;
        const s = sum.toString();
        if (!num.startsWith(s, pos)) break;
        x = y;
        y = sum;
        pos += s.length;
        matched = true;
      }
      if (matched && pos === n) return true;
    }
  }
  return false;
}

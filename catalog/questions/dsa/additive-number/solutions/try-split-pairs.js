function isAdditiveNumber(num) {
  const n = num.length;
  for (let firstLen = 1; firstLen < n; firstLen++) {
    if (num[0] === "0" && firstLen > 1) break;
    const first = BigInt(num.slice(0, firstLen));
    for (let secondLen = 1; firstLen + secondLen < n; secondLen++) {
      if (num[firstLen] === "0" && secondLen > 1) break;
      let x = first;
      let y = BigInt(num.slice(firstLen, firstLen + secondLen));
      let pos = firstLen + secondLen;
      let matched = false;
      while (pos < n) {
        const total = x + y;
        const needed = total.toString();
        if (!num.startsWith(needed, pos)) break;
        x = y;
        y = total;
        pos += needed.length;
        matched = true;
      }
      if (matched && pos === n) return true;
    }
  }
  return false;
}

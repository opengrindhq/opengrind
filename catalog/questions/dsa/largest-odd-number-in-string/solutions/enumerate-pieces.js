function largestOddNumber(num) {
  // The piece without its leading zeros, so longer means larger.
  const strip = (piece) => piece.replace(/^0+/, "");
  let best = "";
  const n = num.length;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j <= n; j++) {
      const piece = num.slice(i, j);
      if (Number(piece[piece.length - 1]) % 2 === 0) continue;
      const value = strip(piece);
      const bestValue = strip(best);
      const larger = value.length !== bestValue.length
        ? value.length > bestValue.length
        : value > bestValue;
      if (larger) best = piece;
    }
  }
  return best;
}

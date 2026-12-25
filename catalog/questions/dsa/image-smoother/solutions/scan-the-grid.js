function imageSmoother(img) {
  const rows = img.length;
  const cols = img[0].length;
  const out = Array.from({ length: rows }, () => new Array(cols).fill(0));
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const block = [];
      for (let rr = 0; rr < rows; rr++) {
        for (let cc = 0; cc < cols; cc++) {
          if (Math.abs(rr - r) <= 1 && Math.abs(cc - c) <= 1) {
            block.push([rr, cc]);
          }
        }
      }
      let total = 0;
      for (const [rr, cc] of block) total += img[rr][cc];
      const count = block.length;
      out[r][c] = Math.floor(total / count);
    }
  }
  return out;
}

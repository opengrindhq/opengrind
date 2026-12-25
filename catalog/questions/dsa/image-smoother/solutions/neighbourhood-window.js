function imageSmoother(img) {
  const rows = img.length;
  const cols = img[0].length;
  const out = Array.from({ length: rows }, () => new Array(cols).fill(0));
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const block = [];
      for (let dr = -1; dr <= 1; dr++) {
        for (let dc = -1; dc <= 1; dc++) {
          const rr = r + dr;
          const cc = c + dc;
          if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) {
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

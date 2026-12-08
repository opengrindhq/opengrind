function imageSmoother(img) {
  const rows = img.length;
  const cols = img[0].length;
  const out = [];
  for (let r = 0; r < rows; r++) {
    const line = new Array(cols).fill(0);
    for (let c = 0; c < cols; c++) {
      let total = 0;
      let count = 0;
      for (let dr = -1; dr <= 1; dr++) {
        for (let dc = -1; dc <= 1; dc++) {
          const rr = r + dr;
          const cc = c + dc;
          if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) {
            total += img[rr][cc];
            count++;
          }
        }
      }
      line[c] = Math.floor(total / count);
    }
    out.push(line);
  }
  return out;
}

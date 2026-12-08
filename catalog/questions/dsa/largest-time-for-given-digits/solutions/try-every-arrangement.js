function largestTimeFromDigits(arr) {
  let best = "";
  for (let a = 0; a < 4; a++) {
    for (let b = 0; b < 4; b++) {
      for (let c = 0; c < 4; c++) {
        for (let d = 0; d < 4; d++) {
          if (new Set([a, b, c, d]).size < 4) {
            continue;
          }
          const hour = 10 * arr[a] + arr[b];
          const minute = 10 * arr[c] + arr[d];
          if (hour < 24 && minute < 60) {
            const text = `${String(hour).padStart(2, "0")}:${String(minute).padStart(2, "0")}`;
            if (text > best) {
              best = text;
            }
          }
        }
      }
    }
  }
  return best;
}

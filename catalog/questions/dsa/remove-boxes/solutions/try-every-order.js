function removeBoxes(boxes) {
  // The highest score for a row that still stands.
  function bestFrom(row) {
    let best = 0;
    for (let i = 0; i < row.length; i++) {
      for (let j = i; j < row.length; j++) {
        if (row[j] !== row[i]) break;
        const size = j - i + 1;
        const score = size * size;
        const rest = bestFrom([...row.slice(0, i), ...row.slice(j + 1)]);
        best = Math.max(best, score + rest);
      }
    }
    return best;
  }

  return bestFrom(boxes);
}

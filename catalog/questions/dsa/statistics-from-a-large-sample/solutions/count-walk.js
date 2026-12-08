function sampleStats(count) {
  let total = 0, weighted = 0, lo = -1, hi = -1, mode = 0;
  for (let v = 0; v < count.length; v++) {
    total += count[v];
    weighted += v * count[v];
    if (count[v] > 0) {
      if (lo < 0) lo = v;
      hi = v;
    }
    if (count[v] > count[mode]) mode = v;
  }
  const valueAt = (position) => {
    let seen = 0;
    for (let v = 0; v < count.length; v++) {
      seen += count[v];
      if (seen > position) return v;
    }
    return -1;
  };
  const median = total % 2 === 1
    ? valueAt(Math.floor(total / 2))
    : (valueAt(total / 2 - 1) + valueAt(total / 2)) / 2;
  return [lo, hi, weighted / total, median, mode];
}

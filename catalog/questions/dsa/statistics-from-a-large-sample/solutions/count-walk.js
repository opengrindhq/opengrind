function sampleStats(count) {
  let total = 0, weighted = 0;
  let minimum = -1, maximum = -1, mode = 0;
  for (let v = 0; v < count.length; v++) {
    const copies = count[v];
    if (copies === 0) continue;  // v is not in the sample
    if (minimum < 0) minimum = v;
    maximum = v;
    const part = v * copies;
    total += copies;
    weighted += part;
    if (copies > count[mode]) mode = v;
  }

  // The value at this 0-based place in the sorted sample: walk the counts until they pass it.
  const valueAt = (place) => {
    let seen = 0;
    for (let v = 0; v < count.length; v++) {
      const copies = count[v];
      seen += copies;
      if (seen > place) return v;
    }
    return -1;
  };

  let median;
  if (total % 2 === 1) {
    median = valueAt(Math.floor(total / 2));
  } else {
    const low = valueAt(total / 2 - 1);
    const high = valueAt(total / 2);
    median = (low + high) / 2;
  }
  return [minimum, maximum, weighted / total, median, mode];
}

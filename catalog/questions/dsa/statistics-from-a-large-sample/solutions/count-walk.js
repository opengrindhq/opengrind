function sampleStats(count) {
  const present = [];  // the values in the sample, smallest first
  for (let v = 0; v < count.length; v++) {
    if (count[v] > 0) present.push(v);
  }
  const minimum = present[0], maximum = present[present.length - 1];
  let total = 0, weighted = 0;
  let mode = minimum;
  for (const v of present) {
    const copies = count[v];
    const part = v * copies;
    total += copies;
    weighted += part;
    if (copies > count[mode]) mode = v;
  }

  // The value at this 0-based place in the sorted sample: walk the counts until they pass it.
  const valueAt = (place) => {
    let seen = 0;
    for (const v of present) {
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

function sampleStats(count) {
  const present = [];  // the values in the sample
  for (let v = 0; v < count.length; v++) {
    if (count[v] > 0) present.push(v);
  }
  const xs = [];
  for (const v of present) {
    const copies = count[v];
    for (let i = 0; i < copies; i++) xs.push(v);
  }
  xs.sort((a, b) => a - b);
  const n = xs.length;
  let median;
  if (n % 2 === 1) {
    median = xs[Math.floor(n / 2)];
  } else {
    const low = xs[n / 2 - 1], high = xs[n / 2];
    median = (low + high) / 2;
  }
  let sum = 0;
  for (const x of xs) sum += x;
  const mean = sum / n;
  let mode = present[0];
  for (const v of present) {
    if (count[v] > count[mode]) mode = v;
  }
  return [xs[0], xs[n - 1], mean, median, mode];
}

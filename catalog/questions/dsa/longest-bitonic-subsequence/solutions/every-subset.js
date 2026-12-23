function longestBitonicSubsequence(arr) {
  const n = arr.length;
  let best = 0;
  // Each value of mask is one choice: its binary digit i says whether element i is kept.
  for (let mask = 1; mask < 2 ** n; mask++) {
    const seq = [];
    for (let i = 0; i < n; i++)
      if (Math.floor(mask / 2 ** i) % 2 === 1) seq.push(arr[i]);
    let k = 0;
    while (k + 1 < seq.length && seq[k] < seq[k + 1]) k++; // climb as far as it rises
    while (k + 1 < seq.length && seq[k] > seq[k + 1]) k++; // then go down as far as it falls
    if (k === seq.length - 1) best = Math.max(best, seq.length);
  }
  return best;
}

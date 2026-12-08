function numDifferentIntegers(word) {
  const seen = new Set();
  let i = 0;
  const n = word.length;
  while (i < n) {
    if (word[i] >= '0' && word[i] <= '9') {
      let j = i;
      while (j < n && word[j] >= '0' && word[j] <= '9') j++;
      const digits = word.slice(i, j);
      let k = 0;
      // Keep the last 0 when the run is all zeros.
      while (k < digits.length - 1 && digits[k] === '0') k++;
      seen.add(digits.slice(k));
      i = j;
    } else {
      i++;
    }
  }
  return seen.size;
}

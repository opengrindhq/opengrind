function longestBitonicSubsequence(arr) {
  const n = arr.length;
  const rise = new Array(n).fill(1); // longest strictly rising run ending at each element
  for (let end = 0; end < n; end++)
    for (let j = 0; j < end; j++)
      if (arr[j] < arr[end]) rise[end] = Math.max(rise[end], rise[j] + 1);
  const fall = new Array(n).fill(1); // longest strictly falling run starting at each element
  for (let start = n - 1; start >= 0; start--)
    for (let j = start + 1; j < n; j++)
      if (arr[j] < arr[start]) fall[start] = Math.max(fall[start], fall[j] + 1);
  let best = 0;
  for (let top = 0; top < n; top++) {
    const length = rise[top] + fall[top] - 1; // the top is counted in both runs
    best = Math.max(best, length);
  }
  return best;
}

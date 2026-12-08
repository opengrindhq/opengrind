function longestBitonicSubsequence(arr) {
  const n = arr.length;
  const rise = new Array(n).fill(1); // longest strictly rising run ending at i
  const fall = new Array(n).fill(1); // longest strictly falling run starting at i
  for (let i = 0; i < n; i++)
    for (let j = 0; j < i; j++)
      if (arr[j] < arr[i]) rise[i] = Math.max(rise[i], rise[j] + 1);
  for (let i = n - 1; i >= 0; i--)
    for (let j = i + 1; j < n; j++)
      if (arr[j] < arr[i]) fall[i] = Math.max(fall[i], fall[j] + 1);
  let best = 0;
  for (let i = 0; i < n; i++) best = Math.max(best, rise[i] + fall[i] - 1);
  return best;
}

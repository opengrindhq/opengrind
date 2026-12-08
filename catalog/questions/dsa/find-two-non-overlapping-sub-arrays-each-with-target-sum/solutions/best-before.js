function minSumOfLengths(arr, target) {
  const INF = Infinity;
  const n = arr.length;

  // shortest[i]: the shortest target-sum subarray that ends at or before index i
  const shortest = new Array(n);
  let best = INF;
  let left = 0;
  let window = 0;
  for (let right = 0; right < n; right++) {
    window += arr[right];
    while (window > target) {
      window -= arr[left];
      left++;
    }
    if (window === target) best = Math.min(best, right - left + 1);
    shortest[right] = best;
  }

  let answer = INF;
  left = 0;
  window = 0;
  for (let right = 0; right < n; right++) {
    window += arr[right];
    while (window > target) {
      window -= arr[left];
      left++;
    }
    if (window === target && left > 0 && shortest[left - 1] < INF) {
      answer = Math.min(answer, (right - left + 1) + shortest[left - 1]);
    }
  }
  return answer === INF ? -1 : answer;
}

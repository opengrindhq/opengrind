function minSumOfLengths(arr, target) {
  const INF = Infinity;
  const n = arr.length;

  // shortestBy[i]: the length of the shortest target-sum run that ends at or before index i
  const shortestBy = new Array(n).fill(INF);
  let best = INF;
  let left = 0;
  let window = 0;
  for (let right = 0; right < n; right++) {
    window += arr[right];
    while (window > target) {
      window -= arr[left];
      left++;
    }
    if (window === target) {
      const length = right - left + 1;
      best = Math.min(best, length);
    }
    shortestBy[right] = best;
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
    if (window === target) {
      const length = right - left + 1;
      // The partner must finish before this run starts.
      if (left > 0 && shortestBy[left - 1] < INF) {
        const total = length + shortestBy[left - 1];
        answer = Math.min(answer, total);
      }
    }
  }
  return answer === INF ? -1 : answer;
}

function maximumStrength(nums, k) {
  const NEG = -Infinity;
  // finished[j]: the best total of j subarrays that have all ended.
  // stillOpen[j]: the best total when subarray j includes the current element.
  const finished = new Array(k + 1).fill(NEG);
  const stillOpen = new Array(k + 1).fill(NEG);
  finished[0] = 0;
  for (const x of nums) {
    // From k down to 1, so finished[j - 1] has not seen x yet.
    for (let j = k; j >= 1; j--) {
      const weight = j % 2 === 1 ? k - j + 1 : -(k - j + 1);
      const push = weight * x;
      const extend = stillOpen[j];
      const begin = finished[j - 1];
      const start = Math.max(extend, begin);
      if (start > NEG) stillOpen[j] = start + push;
      const leaveOut = finished[j];
      finished[j] = Math.max(leaveOut, stillOpen[j]);
    }
  }
  return finished[k];
}

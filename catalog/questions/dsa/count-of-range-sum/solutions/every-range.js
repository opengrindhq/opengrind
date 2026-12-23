function countRangeSum(nums, lower, upper) {
  const prefix = [0];
  for (const x of nums) prefix.push(prefix[prefix.length - 1] + x);
  let count = 0;
  for (let i = 0; i < prefix.length; i++) {
    for (let j = i + 1; j < prefix.length; j++) {
      // The numbers from position i up to, but not including, position j.
      const stretch = prefix[j] - prefix[i];
      const fits = lower <= stretch && stretch <= upper;
      if (fits) count++;
    }
  }
  return count;
}

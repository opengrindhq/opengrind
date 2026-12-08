function smallestTrimmedNumbers(nums, queries) {
  return queries.map(([k, trim]) => {
    const order = nums.map((_, i) => i);
    order.sort((a, b) => {
      const sa = nums[a].slice(-trim), sb = nums[b].slice(-trim);
      if (sa !== sb) return sa < sb ? -1 : 1;
      return a - b;
    });
    return order[k - 1];
  });
}

function minimumIncompatibility(nums, k) {
  const n = nums.length;
  const size = n / k;
  const groups = Array.from({ length: k }, () => []);

  // The least total over every way to deal out nums from i on, with the values before it already in groups.
  function deal(i) {
    if (i === n) {
      let total = 0;
      for (const group of groups) total += Math.max(...group) - Math.min(...group);
      return total;
    }
    let least = Infinity;
    for (const group of groups) {
      if (group.length < size && !group.includes(nums[i])) {
        group.push(nums[i]);
        least = Math.min(least, deal(i + 1));
        group.pop();
      }
    }
    return least;
  }

  const answer = deal(0);
  return answer === Infinity ? -1 : answer;
}

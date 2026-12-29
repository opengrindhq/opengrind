function smallestTrimmedNumbers(nums, queries) {
  const answer = [];
  for (const [k, trim] of queries) {
    const pairs = nums.map((num, i) => [num.slice(-trim), i]);
    // Strings of one length compare like the numbers they stand for; equal ones fall back to the index.
    pairs.sort((a, b) => {
      if (a[0] !== b[0]) return a[0] < b[0] ? -1 : 1;
      return a[1] - b[1];
    });
    const [trimmed, index] = pairs[k - 1];
    answer.push(index);
  }
  return answer;
}

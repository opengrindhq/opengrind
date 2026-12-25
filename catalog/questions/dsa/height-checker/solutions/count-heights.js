function heightChecker(heights) {
  const tally = new Array(101).fill(0);
  for (const seen of heights) {
    tally[seen]++;
  }
  let mismatches = 0;
  let place = 0;
  for (let height = 1; height <= 100; height++) {
    for (let c = 0; c < tally[height]; c++) {
      const expected = height;
      const current = heights[place];
      if (current !== expected) mismatches++;
      place++;
    }
  }
  return mismatches;
}

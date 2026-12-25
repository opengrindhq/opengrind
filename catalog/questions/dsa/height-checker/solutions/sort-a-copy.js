function heightChecker(heights) {
  const expected = [...heights].sort((a, b) => a - b);
  let mismatches = 0;
  for (let place = 0; place < heights.length; place++) {
    if (heights[place] !== expected[place]) mismatches++;
  }
  return mismatches;
}

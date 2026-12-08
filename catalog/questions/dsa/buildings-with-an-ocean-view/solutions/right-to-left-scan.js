function oceanViewBuildings(heights) {
  const result = [];
  let tallest = 0;
  for (let i = heights.length - 1; i >= 0; i--) {
    if (heights[i] > tallest) {
      result.push(i);
      tallest = heights[i];
    }
  }
  result.reverse();
  return result;
}

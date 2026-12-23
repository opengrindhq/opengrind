function oceanViewBuildings(heights) {
  const result = [];
  let tallestRight = 0;
  for (let i = heights.length - 1; i >= 0; i--) {
    if (heights[i] > tallestRight) {
      result.push(i);
      tallestRight = heights[i];
    }
  }
  result.reverse();
  return result;
}

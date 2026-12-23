function oceanViewBuildings(heights) {
  const result = [];
  for (let i = 0; i < heights.length; i++) {
    let hasView = true;
    for (let j = i + 1; j < heights.length; j++) {
      if (heights[j] >= heights[i]) {
        hasView = false;
        break;
      }
    }
    if (hasView) result.push(i);
  }
  return result;
}

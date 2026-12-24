function deleteAndEarn(nums) {
  const top = Math.max(...nums);
  const points = new Array(top + 1).fill(0);
  for (const x of nums) points[x] += x;
  // The best totals from the values up to two back, and up to one back.
  let twoBack = 0, oneBack = 0;
  for (let v = 1; v <= top; v++) {
    const take = twoBack + points[v];  // taking v rules out v - 1
    const skip = oneBack;
    twoBack = oneBack;
    oneBack = Math.max(take, skip);
  }
  return oneBack;
}

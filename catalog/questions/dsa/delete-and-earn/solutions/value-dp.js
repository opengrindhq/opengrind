function deleteAndEarn(nums) {
  const top = Math.max(...nums);
  const points = new Array(top + 1).fill(0);
  for (const x of nums) points[x] += x;
  let twoBack = 0, oneBack = 0;
  for (let v = 1; v <= top; v++) {
    const next = Math.max(oneBack, twoBack + points[v]);
    twoBack = oneBack;
    oneBack = next;
  }
  return oneBack;
}

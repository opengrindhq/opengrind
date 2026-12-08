function findMaxValueOfEquation(points, k) {
  let best = null;
  const window = []; // indices of earlier points, scores (y - x) decreasing from head to end
  let head = 0;
  for (let j = 0; j < points.length; j++) {
    const [xj, yj] = points[j];
    while (head < window.length && xj - points[window[head]][0] > k) head++;
    if (head < window.length) {
      const i = window[head];
      const value = (points[i][1] - points[i][0]) + yj + xj;
      if (best === null || value > best) best = value;
    }
    const score = yj - xj;
    while (window.length > head && points[window[window.length - 1]][1] - points[window[window.length - 1]][0] <= score) {
      window.pop();
    }
    window.push(j);
  }
  return best;
}

function findMaxValueOfEquation(points, k) {
  let best = null;
  const early = []; // early[i] = y - x: what point i adds as the earlier point of a pair
  // Indices of points still worth pairing with, early scores falling from front to back. The front is at head.
  const window = [];
  let head = 0;
  for (let j = 0; j < points.length; j++) {
    const [xj, yj] = points[j];
    early.push(yj - xj);
    const late = yj + xj; // what point j adds as the later point of a pair
    // x only grows, so a front that is too far away is out of reach for good.
    while (head < window.length && xj - points[window[head]][0] > k) head++;
    if (head < window.length) {
      const i = window[head];
      const value = early[i] + late;
      if (best === null || value > best) best = value;
    }
    // A point that scores no more than point j goes out of reach sooner, so it is never needed again.
    while (window.length > head && early[window[window.length - 1]] <= early[j]) window.pop();
    window.push(j);
  }
  return best;
}

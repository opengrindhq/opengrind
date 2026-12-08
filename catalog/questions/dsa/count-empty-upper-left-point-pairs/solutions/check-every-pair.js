function numberOfPairs(points) {
  const n = points.length;
  let count = 0;
  for (let i = 0; i < n; i++)
    for (let j = 0; j < n; j++) {
      if (i === j) continue;
      const [ax, ay] = points[i];
      const [bx, by] = points[j];
      if (ax > bx || ay < by) continue;
      let empty = true;
      for (let k = 0; k < n && empty; k++) {
        if (k === i || k === j) continue;
        const [px, py] = points[k];
        if (ax <= px && px <= bx && by <= py && py <= ay) empty = false;
      }
      if (empty) count++;
    }
  return count;
}

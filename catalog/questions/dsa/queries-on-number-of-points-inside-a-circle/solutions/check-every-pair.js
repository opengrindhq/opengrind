function countPoints(points, queries) {
  const answers = [];
  for (const [cx, cy, r] of queries) {
    const limit = r * r;
    let inside = 0;
    for (const [x, y] of points) {
      const dx = x - cx;
      const dy = y - cy;
      const squared = dx * dx + dy * dy;
      if (squared <= limit) inside++;
    }
    answers.push(inside);
  }
  return answers;
}

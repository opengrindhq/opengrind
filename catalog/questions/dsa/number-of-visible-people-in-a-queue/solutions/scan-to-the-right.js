function canSeePersonsCount(heights) {
  const n = heights.length;
  const answer = new Array(n).fill(0);
  for (let i = 0; i < n; i++) {
    let seen = 0;
    let tallestBetween = 0;
    for (let j = i + 1; j < n; j++) {
      const viewer = heights[i];
      const other = heights[j];
      const shorter = Math.min(viewer, other);
      const visible = shorter > tallestBetween; // everyone between must be shorter than both
      if (visible) seen++;
      tallestBetween = Math.max(tallestBetween, other);
    }
    answer[i] = seen;
  }
  return answer;
}

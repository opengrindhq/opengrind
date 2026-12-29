function countCopies(original, bounds) {
  let count = 0;
  for (let first = bounds[0][0]; first <= bounds[0][1]; first++) {
    const moved = first - original[0];
    let fits = true;
    for (let i = 0; i < original.length; i++) {
      const value = original[i] + moved;
      if (value < bounds[i][0] || value > bounds[i][1]) {
        fits = false;
        break;
      }
    }
    if (fits) count++;
  }
  return count;
}

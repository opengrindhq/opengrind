function triangleNumber(nums) {
  const sides = [...nums].sort((x, y) => x - y);
  let count = 0;
  for (let k = sides.length - 1; k >= 2; k--) {
    const longest = sides[k];
    let i = 0, j = k - 1;
    while (i < j) {
      const shortest = sides[i], mid = sides[j];
      const total = shortest + mid;
      if (total > longest) {
        // Every position from i up to j - 1 also reaches past the longest side together with j.
        const found = j - i;
        count += found;
        j--;
      } else {
        i++;
      }
    }
  }
  return count;
}

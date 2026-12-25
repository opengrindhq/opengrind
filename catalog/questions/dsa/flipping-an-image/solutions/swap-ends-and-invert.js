function flipAndInvertImage(image) {
  const result = image.map((row) => row.slice());
  for (let r = 0; r < result.length; r++) {
    const row = result[r];
    let left = 0, right = row.length - 1;
    while (left <= right) { // equal on the middle cell, which still needs inverting
      const first = row[left], last = row[right];
      row[left] = 1 - last;
      row[right] = 1 - first;
      left++;
      right--;
    }
  }
  return result;
}

function flipAndInvertImage(image) {
  return image.map((original) => {
    const row = original.slice();
    let left = 0;
    let right = row.length - 1;
    while (left <= right) {
      const a = row[left];
      const b = row[right];
      row[left] = 1 - b;
      row[right] = 1 - a;
      left++;
      right--;
    }
    return row;
  });
}

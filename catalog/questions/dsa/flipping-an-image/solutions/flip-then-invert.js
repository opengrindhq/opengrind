function flipAndInvertImage(image) {
  const result = [];
  for (const row of image) {
    const flipped = row.slice().reverse();
    const inverted = [];
    for (const value of flipped) {
      inverted.push(1 - value);
    }
    result.push(inverted);
  }
  return result;
}

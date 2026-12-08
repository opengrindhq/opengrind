function maxChunksToSorted(arr) {
  let chunks = 0, highest = -1;
  for (let i = 0; i < arr.length; i++) {
    highest = Math.max(highest, arr[i]);
    if (highest === i) {
      chunks++;
    }
  }
  return chunks;
}

function countOccurrences(arr, target) {
  let count = 0;
  for (let i = 0; i < arr.length; i++) {
    const value = arr[i];
    if (value === target) count++;
  }
  return count;
}

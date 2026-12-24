function validMountainArray(arr) {
  const n = arr.length;
  let peak = 0;
  while (peak + 1 < n && arr[peak] < arr[peak + 1]) peak++;
  if (peak === 0 || peak === n - 1) return false;
  let end = peak;
  while (end + 1 < n && arr[end] > arr[end + 1]) end++;
  const reached = end === n - 1;
  return reached;
}

function canFormArray(arr, pieces) {
  const byFirst = new Map();
  for (const piece of pieces) {
    byFirst.set(piece[0], piece);
  }
  let i = 0;
  while (i < arr.length) {
    const piece = byFirst.get(arr[i]);
    if (!piece) return false;
    for (const v of piece) {
      if (i >= arr.length || arr[i] !== v) return false;
      i++;
    }
  }
  return true;
}

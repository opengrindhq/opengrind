function maxChunksToSorted(arr) {
  const n = arr.length;
  const target = [...arr].sort((a, b) => a - b);
  let best = 0;
  // Each bit says whether to cut after that position.
  for (let cuts = 0; cuts < 1 << (n - 1); cuts++) {
    const pieces = [];
    let start = 0;
    for (let i = 0; i < n - 1; i++) {
      if ((cuts >> i) & 1) {
        pieces.push(arr.slice(start, i + 1));
        start = i + 1;
      }
    }
    pieces.push(arr.slice(start));
    const joined = [];
    for (const piece of pieces) {
      joined.push(...[...piece].sort((a, b) => a - b));
    }
    if (joined.every((value, i) => value === target[i])) {
      best = Math.max(best, pieces.length);
    }
  }
  return best;
}

function maxValue(values, weights, capacity) {
  // best[room] is the most value a bag with that much room can hold.
  const best = new Array(capacity + 1).fill(0);
  for (let room = 1; room <= capacity; room++) {
    // Anything that fits in a smaller bag still fits in this one.
    let most = best[room - 1];
    for (let i = 0; i < values.length; i++) {
      if (weights[i] <= room) {
        const left = room - weights[i];
        const total = best[left] + values[i];
        most = Math.max(most, total);
      }
    }
    best[room] = most;
  }
  return best[capacity];
}

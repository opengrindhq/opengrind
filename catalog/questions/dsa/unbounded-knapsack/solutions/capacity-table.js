function maxValue(values, weights, capacity) {
  const best = new Array(capacity + 1).fill(0);
  for (let room = 1; room <= capacity; room++) {
    best[room] = best[room - 1];
    for (let i = 0; i < values.length; i++) {
      if (weights[i] <= room) {
        best[room] = Math.max(best[room], best[room - weights[i]] + values[i]);
      }
    }
  }
  return best[capacity];
}

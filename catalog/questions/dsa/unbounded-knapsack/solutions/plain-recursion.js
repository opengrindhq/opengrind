function maxValue(values, weights, capacity) {
  // The most value that fits in `room`. Putting nothing in is allowed, and worth 0.
  function fill(room) {
    let most = 0;
    for (let i = 0; i < values.length; i++) {
      if (weights[i] <= room) {
        const left = room - weights[i];
        const rest = fill(left); // the most the room left can hold
        const total = rest + values[i];
        most = Math.max(most, total);
      }
    }
    return most;
  }
  const result = fill(capacity);
  return result;
}

function fillKnapsack(m, capacity, weights, colors) {
  const groups = Array.from({ length: m }, () => []);
  weights.forEach((w, i) => groups[colors[i] - 1].push(w));

  // The smallest room left once one stone of every color from this one on is picked, or -1 if none fits.
  function smallestRoom(color, room) {
    if (color === m) return room;
    let smallest = -1;
    for (const w of groups[color]) {
      if (w > room) continue;
      const left = smallestRoom(color + 1, room - w);
      if (left !== -1 && (smallest === -1 || left < smallest)) smallest = left;
    }
    return smallest;
  }

  return smallestRoom(0, capacity);
}

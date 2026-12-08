function moveMarbles(positions, sources, targets) {
  const occupied = new Set(positions);
  for (let i = 0; i < sources.length; i++) {
    occupied.delete(sources[i]);
    occupied.add(targets[i]);
  }
  return [...occupied].sort((a, b) => a - b);
}

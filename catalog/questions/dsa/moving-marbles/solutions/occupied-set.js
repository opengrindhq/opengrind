function moveMarbles(positions, sources, targets) {
  const occupied = new Set(positions);
  for (let i = 0; i < sources.length; i++) {
    const src = sources[i], dst = targets[i];
    occupied.delete(src);
    occupied.add(dst);
  }
  return [...occupied].sort((a, b) => a - b);
}

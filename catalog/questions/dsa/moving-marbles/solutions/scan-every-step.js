function moveMarbles(positions, sources, targets) {
  const marbles = [...positions];
  for (let s = 0; s < sources.length; s++) {
    const src = sources[s], dst = targets[s];
    for (let i = 0; i < marbles.length; i++) {
      if (marbles[i] === src) marbles[i] = dst;
    }
  }
  return [...new Set(marbles)].sort((a, b) => a - b);
}

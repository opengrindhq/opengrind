function minMaxDistance(positions, k) {
  const gaps = [];
  for (let i = 1; i < positions.length; i++) gaps.push(positions[i] - positions[i - 1]);
  const parts = gaps.map(() => 1); // how many equal pieces each gap is cut into
  const pieces = [...gaps]; // how long those pieces are
  for (let station = 1; station <= k; station++) {
    // Only a station in the gap with the longest pieces can bring the largest distance down.
    const widest = indexOfLongest(pieces);
    parts[widest]++;
    pieces[widest] = gaps[widest] / parts[widest];
  }
  return pieces[indexOfLongest(pieces)];
}

function indexOfLongest(pieces) {
  let widest = 0;
  for (let i = 1; i < pieces.length; i++) {
    if (pieces[i] > pieces[widest]) widest = i;
  }
  return widest;
}

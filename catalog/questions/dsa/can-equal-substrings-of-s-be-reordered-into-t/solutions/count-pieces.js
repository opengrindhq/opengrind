function canReorderPieces(s, t, k) {
  const size = s.length / k;
  const balance = new Map();
  for (let i = 0; i < s.length; i += size) {
    const piece = s.slice(i, i + size);
    balance.set(piece, (balance.get(piece) || 0) + 1);
  }
  for (let i = 0; i < t.length; i += size) {
    const piece = t.slice(i, i + size);
    balance.set(piece, (balance.get(piece) || 0) - 1);
  }
  for (const count of balance.values()) {
    if (count !== 0) return false;
  }
  return true;
}

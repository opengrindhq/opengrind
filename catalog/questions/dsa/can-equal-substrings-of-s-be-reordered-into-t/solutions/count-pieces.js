function canReorderPieces(s, t, k) {
  const size = s.length / k;
  const piecesOfS = [];
  const piecesOfT = [];
  for (let i = 0; i < s.length; i += size) piecesOfS.push(s.slice(i, i + size));
  for (let i = 0; i < t.length; i += size) piecesOfT.push(t.slice(i, i + size));
  const balance = new Map();
  for (const piece of piecesOfS) balance.set(piece, (balance.get(piece) || 0) + 1);
  for (const piece of piecesOfT) balance.set(piece, (balance.get(piece) || 0) - 1);
  for (const count of balance.values()) {
    if (count !== 0) return false;
  }
  return true;
}

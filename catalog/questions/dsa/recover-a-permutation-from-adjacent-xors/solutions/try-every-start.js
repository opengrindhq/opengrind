function decode(encoded) {
  const n = encoded.length + 1;
  for (let first = 1; first <= n; first++) {
    const perm = [first];
    for (const value of encoded) perm.push(perm[perm.length - 1] ^ value);
    const ordered = [...perm].sort((a, b) => a - b);
    if (ordered.every((number, i) => number === i + 1)) return perm;
  }
  return [];
}

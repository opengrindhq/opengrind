function decode(encoded) {
  const n = encoded.length + 1;
  let total = 0;
  for (let v = 1; v <= n; v++) total ^= v;
  let odd = 0;
  for (let i = 1; i < n - 1; i += 2) odd ^= encoded[i];
  const first = total ^ odd;
  const perm = [first];
  for (const x of encoded) {
    const previous = perm[perm.length - 1];
    const value = previous ^ x;
    perm.push(value);
  }
  return perm;
}

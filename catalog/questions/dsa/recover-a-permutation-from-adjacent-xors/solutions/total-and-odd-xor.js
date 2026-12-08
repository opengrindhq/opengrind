function decode(encoded) {
  const n = encoded.length + 1;
  let total = 0;
  for (let v = 1; v <= n; v++) total ^= v;
  let odd = 0;
  for (let i = 1; i < n - 1; i += 2) odd ^= encoded[i];
  const perm = [total ^ odd];
  for (let i = 0; i < n - 1; i++) perm.push(perm[i] ^ encoded[i]);
  return perm;
}

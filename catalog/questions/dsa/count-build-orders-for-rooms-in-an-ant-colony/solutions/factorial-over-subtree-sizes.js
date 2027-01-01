function waysToBuildRooms(prevRoom) {
  const MOD = 1000000007n;
  const n = prevRoom.length;
  const children = Array.from({ length: n }, () => []);
  for (let room = 1; room < n; room++) children[prevRoom[room]].push(room);
  const order = [0];
  for (let k = 0; k < order.length; k++) {
    for (const child of children[order[k]]) order.push(child);
  }
  const size = new Array(n).fill(1);
  for (let k = n - 1; k >= 1; k--) {
    const room = order[k];
    const above = prevRoom[room];
    size[above] += size[room];
  }
  let product = 1n;
  for (let i = 0; i < n; i++) product = (product * BigInt(size[i])) % MOD;
  let ways = 1n;
  for (let count = 2; count <= n; count++) ways = (ways * BigInt(count)) % MOD;
  return Number((ways * modPow(product, MOD - 2n, MOD)) % MOD);
}

function modPow(base, exp, mod) {
  let result = 1n;
  let b = base % mod;
  let e = exp;
  while (e > 0n) {
    if (e & 1n) result = (result * b) % mod;
    b = (b * b) % mod;
    e >>= 1n;
  }
  return result;
}

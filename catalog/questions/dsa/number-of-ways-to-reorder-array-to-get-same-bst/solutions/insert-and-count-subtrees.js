function numOfWays(nums) {
  const MOD = 1000000007n;
  const n = nums.length;
  // Pascal's triangle of binomial coefficients modulo MOD. Entries stay below MOD, so Number is exact.
  const P = 1000000007;
  const C = [];
  for (let i = 0; i <= n; i++) {
    C.push(new Array(n + 1).fill(0));
    C[i][0] = 1;
    for (let j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % P;
  }
  // Values are 1..n, so index children by value; 0 means no child.
  const left = new Array(n + 1).fill(0);
  const right = new Array(n + 1).fill(0);
  const root = nums[0];
  for (let idx = 1; idx < n; idx++) {
    const v = nums[idx];
    let cur = root;
    for (;;) {
      if (v < cur) {
        if (left[cur]) cur = left[cur];
        else { left[cur] = v; break; }
      } else {
        if (right[cur]) cur = right[cur];
        else { right[cur] = v; break; }
      }
    }
  }
  const size = new Array(n + 1).fill(0);
  let ways = 1n;
  for (let idx = n - 1; idx >= 0; idx--) {
    const node = nums[idx];
    const a = left[node] ? size[left[node]] : 0;
    const b = right[node] ? size[right[node]] : 0;
    size[node] = a + b + 1;
    const mixes = C[a + b][a]; // choose which a of the a + b places the left values take
    // Products can pass 2^53, so multiply as BigInt.
    ways = (ways * BigInt(mixes)) % MOD;
  }
  return Number((ways - 1n + MOD) % MOD);
}

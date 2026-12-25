function maximumScore(nums, k) {
  const MOD = 1000000007n;
  const n = nums.length;
  let top = 1;
  for (const v of nums) top = Math.max(top, v);
  const omega = new Array(top + 1).fill(0);
  for (let p = 2; p <= top; p++) {
    if (omega[p] === 0) {
      for (let m = p; m <= top; m += p) omega[m]++;
    }
  }

  const score = nums.map((v) => omega[v]);
  const left = new Array(n).fill(-1);
  const right = new Array(n).fill(n);
  let st = [];
  for (let i = 0; i < n; i++) {
    while (st.length && score[st[st.length - 1]] < score[i]) st.pop();
    const before = st.length ? st[st.length - 1] : -1;
    left[i] = before;
    st.push(i);
  }
  st = [];
  for (let i = n - 1; i >= 0; i--) {
    while (st.length && score[st[st.length - 1]] <= score[i]) st.pop();
    const after = st.length ? st[st.length - 1] : n;
    right[i] = after;
    st.push(i);
  }

  const powmod = (base, exp) => {
    let r = 1n;
    let b = BigInt(base) % MOD;
    let e = BigInt(exp);
    while (e > 0n) {
      if (e & 1n) r = (r * b) % MOD;
      b = (b * b) % MOD;
      e >>= 1n;
    }
    return r;
  };

  const order = [...Array(n).keys()].sort((a, b) => nums[b] - nums[a]);
  let result = 1n;
  let remaining = k;
  for (const i of order) {
    if (remaining === 0) break;
    const blocks = (i - left[i]) * (right[i] - i);
    const take = Math.min(remaining, blocks);
    result = (result * powmod(nums[i], take)) % MOD;
    remaining -= take;
  }
  return Number(result);
}

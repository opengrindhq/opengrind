function firstDayBeenInAllRooms(nextVisit) {
  const mod = 1000000007;
  const n = nextVisit.length;
  const before = new Array(n + 1).fill(0);
  for (let i = 0; i + 1 < n; i++) {
    const days = (((2 + before[i] - before[nextVisit[i]]) % mod) + mod) % mod;
    before[i + 1] = (before[i] + days) % mod;
  }
  return before[n - 1];
}

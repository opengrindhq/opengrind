function numberOfWays(corridor) {
  const MOD = 1000000007;
  const n = corridor.length;
  let count = 0;
  // Try every set of dividers: mask[i-1] means a divider between positions i-1 and i.
  // mask counts up in binary, lowest bit first; its last slot turns true when every set is tried.
  const mask = new Array(n).fill(false);
  while (!mask[n - 1]) {
    const sections = [];
    let start = 0;
    for (let i = 1; i <= n; i++) {
      if (i === n || mask[i - 1]) {
        sections.push(corridor.slice(start, i));
        start = i;
      }
    }
    const seats = sections.map((section) => section.split('S').length - 1);
    if (seats.every((held) => held === 2)) count++;
    let bit = 0;
    while (mask[bit]) mask[bit++] = false;
    mask[bit] = true;
  }
  return count % MOD;
}

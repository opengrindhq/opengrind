function possibleStringCount(word, k) {
  const MOD = 1000000007;
  const runs = [];
  for (let i = 0; i < word.length; ) {
    let j = i;
    while (j < word.length && word[j] === word[i]) j++;
    runs.push(j - i);
    i = j;
  }
  // A product below 1000000007 times a length of at most 500000 still fits a number exactly.
  let total = 1;
  for (const length of runs) total = (total * length) % MOD;
  const r = runs.length;
  // Every run keeps at least one letter, so with k or more runs no text is too short.
  if (r >= k) return total;

  // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
  const need = k - r;
  // ways[j] is how many texts of the runs so far have j extra letters.
  const empty = new Array(need).fill(0);
  empty[0] = 1;
  let ways = empty;
  for (let run = 0; run < r; run++) {
    const length = runs[run];
    const old = ways;
    // running[i] is the sum of the first i counts of the old row.
    const running = new Array(need + 1).fill(0);
    for (let i = 0; i < need; i++) running[i + 1] = running[i] + old[i];
    // This run adds 0 to `most` extra letters, so the text before it had from `low` to j.
    const most = length - 1;
    ways = new Array(need).fill(0);
    for (let j = 0; j < need; j++) {
      const low = Math.max(0, j - most);
      const whole = running[j + 1];
      const cut = running[low];
      ways[j] = (whole - cut) % MOD;
    }
  }
  let short = 0;
  for (const count of ways) short = (short + count) % MOD;
  return (total - short + MOD) % MOD;
}

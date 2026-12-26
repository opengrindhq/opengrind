function maximumImportance(n, roads) {
  const values = new Array(n).fill(0);
  const used = new Array(n + 1).fill(false);
  let best = 0;

  function assign(city) {
    if (city === n) {
      let total = 0;
      for (const [a, b] of roads) total += values[a] + values[b];
      best = Math.max(best, total);
      return;
    }
    for (let value = 1; value <= n; value++) {
      if (used[value]) continue;
      used[value] = true;
      values[city] = value;
      assign(city + 1);
      used[value] = false;
    }
  }

  assign(0);
  return best;
}

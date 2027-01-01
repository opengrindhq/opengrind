function countLineups(n, k) {
  const MOD = 1000000007;
  const lineup = [];
  for (let stick = 1; stick <= n; stick++) lineup.push(stick);
  let total = 0;
  do {
    let tallest = 0;
    const seenAt = []; // the places of the sticks that are seen
    for (let place = 0; place < lineup.length; place++) {
      const stick = lineup[place];
      if (stick > tallest) {
        tallest = stick;
        seenAt.push(place);
      }
    }
    const seen = seenAt.length;
    if (seen === k) total++;
  } while (nextLineup(lineup));
  return total % MOD;
}

// Changes lineup to the next one in dictionary order. Returns false after the last one.
function nextLineup(lineup) {
  let i = lineup.length - 2;
  while (i >= 0 && lineup[i] > lineup[i + 1]) i--;
  if (i < 0) return false;
  let j = lineup.length - 1;
  while (lineup[j] < lineup[i]) j--;
  [lineup[i], lineup[j]] = [lineup[j], lineup[i]];
  for (let a = i + 1, b = lineup.length - 1; a < b; a++, b--) {
    [lineup[a], lineup[b]] = [lineup[b], lineup[a]];
  }
  return true;
}

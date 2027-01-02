function shiftDistance(s, t, nextCost, previousCost) {
  let total = 0;
  for (let i = 0; i < s.length; i++) {
    const a = s.charCodeAt(i) - 97;
    const b = t.charCodeAt(i) - 97;
    const ahead = (b - a + 26) % 26; // shifts needed going forward
    const back = (a - b + 26) % 26; // shifts needed going backward
    let forward = 0;
    for (let step = 0; step < ahead; step++) {
      const up = (a + step) % 26; // the letter this shift leaves
      forward += nextCost[up];
    }
    let backward = 0;
    for (let step = 0; step < back; step++) {
      const down = (a - step + 26) % 26;
      backward += previousCost[down];
    }
    const cheaper = Math.min(forward, backward);
    total += cheaper;
  }
  return total;
}

function stationAtMinutes(dwell, queries) {
  const n = dwell.length;
  const stations = []; // the stops of one loop: out, then back
  const waits = [];
  let loop = 0;
  for (let i = 0; i < 2 * n; i++) {
    const station = i < n ? i + 1 : 2 * n - i;
    stations.push(station);
    waits.push(dwell[station - 1]);
    loop += waits[i];
  }
  const answers = [];
  for (const q of queries) {
    const t = q % loop; // the minute within its loop
    let left = t;
    let k = 0;
    while (left >= waits[k]) { // stop k is over before minute t
      left -= waits[k];
      k++;
    }
    answers.push(stations[k]);
  }
  return answers;
}

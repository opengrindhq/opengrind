function firstDayBeenInAllRooms(nextVisit) {
  const mod = 1000000007;
  const n = nextVisit.length;
  const firstDay = new Array(n).fill(0); // the day each room is first visited
  for (let i = 0; i + 1 < n; i++) {
    const back = nextVisit[i];
    // The trip from back to i took this many days the first time, and takes the same again.
    // Add mod first: after earlier remainders, the difference can be negative.
    const repeat = (firstDay[i] - firstDay[back] + mod) % mod;
    // One day to go back, the repeated trip, and one day to step on.
    const arrive = (firstDay[i] + 1 + repeat + 1) % mod;
    firstDay[i + 1] = arrive;
  }
  return firstDay[n - 1];
}

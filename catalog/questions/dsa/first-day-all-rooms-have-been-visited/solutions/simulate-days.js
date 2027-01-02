function firstDayBeenInAllRooms(nextVisit) {
  const mod = 1000000007;
  const n = nextVisit.length;
  const visits = new Array(n).fill(0);
  let room = 0;
  let day = 0;
  while (true) {
    visits[room] += 1;
    const count = visits[room]; // today's visit included
    if (room === n - 1) {
      return day % mod;
    }
    if (count % 2 === 1) {
      room = nextVisit[room];
    } else {
      room = room + 1;
    }
    day += 1;
  }
}

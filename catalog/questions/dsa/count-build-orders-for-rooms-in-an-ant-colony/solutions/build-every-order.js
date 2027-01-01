function waysToBuildRooms(prevRoom) {
  const MOD = 1000000007;
  const n = prevRoom.length;
  const built = new Array(n).fill(false);
  built[0] = true;
  const order = [0];
  let ways = 0;

  function build() {
    if (order.length === n) {
      const number = ways + 1; // one more finished order
      ways = number;
      return;
    }
    for (let room = 1; room < n; room++) {
      // A room is ready once the room it is joined to is built.
      if (!built[room] && built[prevRoom[room]]) {
        built[room] = true;
        order.push(room);
        build();
        order.pop();
        built[room] = false;
      }
    }
  }

  build();
  return ways % MOD;
}

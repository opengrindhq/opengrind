function sumGame(num) {
  const half = num.length / 2;
  const board = num.split("");
  const spots = [];
  let first = 0;
  let second = 0;
  for (let i = 0; i < num.length; i++) {
    if (num[i] === "?") spots.push(i);
    // 4.5 is the middle of 0 to 9. Halves are exact in a double.
    const worth = num[i] === "?" ? 4.5 : Number(num[i]);
    if (i < half) {
      first += worth;
    } else {
      second += worth;
    }
  }
  if (spots.length % 2 === 1) return true;

  const leads = [first - second];
  for (let turn = 0; turn < spots.length; turn++) {
    const spot = spots[turn];
    const player = turn % 2 === 0 ? "Alice" : "Bob";
    const lead = leads[turn];
    let shift;
    if (player === "Alice") {
      shift = lead >= 0 ? 4.5 : -4.5;
    } else {
      shift = Math.max(-4.5, Math.min(4.5, -lead));
    }
    const digit = spot < half ? 4.5 + shift : 4.5 - shift;
    board[spot] = String(digit);
    const after = lead + shift;
    leads.push(after);
  }
  return leads[leads.length - 1] !== 0;
}

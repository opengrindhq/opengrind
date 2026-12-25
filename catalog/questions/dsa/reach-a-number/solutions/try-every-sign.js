function reachNumber(target) {
  let moves = 1;
  while (true) {
    const route = new Array(moves).fill(0);
    // Each binary digit of the pattern is one move's direction: 0 is right, 1 is left.
    for (let pattern = 0; pattern < 2 ** moves; pattern++) {
      let spot = 0;
      for (let i = 0; i < moves; i++) {
        const left = Math.floor(pattern / 2 ** (moves - 1 - i)) % 2 === 1;
        route[i] = left ? -(i + 1) : i + 1;
        spot += route[i];
      }
      if (spot === target) return moves;
    }
    moves++;
  }
}

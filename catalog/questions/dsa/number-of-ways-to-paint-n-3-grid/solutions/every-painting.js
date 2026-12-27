function numOfWays(n) {
  const MOD = 1000000007;
  // Every way to paint one row: six rows of two colors, then six rows of three colors.
  const rows = ["RYR", "RGR", "YRY", "YGY", "GRG", "GYG", "RYG", "RGY", "YRG", "YGR", "GRY", "GYR"];
  // A painting is a list of places in rows, from the top row down.
  let paintings = rows.map((_, first) => [first]);
  for (let row = 2; row <= n; row++) {
    const longer = [];
    for (const painting of paintings) {
      const above = rows[painting[painting.length - 1]];
      for (let place = 0; place < rows.length; place++) {
        const below = rows[place];
        if (above[0] !== below[0] && above[1] !== below[1] && above[2] !== below[2]) {
          longer.push([...painting, place]);
        }
      }
    }
    paintings = longer;
  }
  const total = paintings.length % MOD;
  return total;
}

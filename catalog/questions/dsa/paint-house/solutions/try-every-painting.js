const COLOURS = ["red", "blue", "green"];

function minPaintCost(costs) {
  const last = costs.length - 1;

  // The least cost of this house and every one after it, when the house before has colour `before`.
  function cheapestFrom(house, before) {
    let best = Infinity;
    for (let colour = 0; colour < 3; colour++) {
      if (colour === before) continue;
      const choice = COLOURS[colour], cost = costs[house][colour];  // the name is only for reading along
      const rest = house < last ? cheapestFrom(house + 1, colour) : 0;
      best = Math.min(best, cost + rest);
    }
    return best;
  }

  const answer = cheapestFrom(0, -1);  // nothing stands before the first house
  return answer;
}

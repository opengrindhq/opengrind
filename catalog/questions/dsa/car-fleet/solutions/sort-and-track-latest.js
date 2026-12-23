function carFleet(target, position, speed) {
  const order = position.map((_, i) => i).sort((a, b) => position[b] - position[a]);
  let latestDist = 0, latestSpeed = 1, fleets = 0;
  for (const i of order) {
    const dist = target - position[i];
    const spd = speed[i];
    const hours = dist / spd;  // the car's time alone, only for reading along: it may be rounded
    // Is hours later than the latest so far? Compare the two fractions without dividing.
    if (dist * latestSpeed > latestDist * spd) {
      fleets++;
      latestDist = dist;
      latestSpeed = spd;
    }
  }
  return fleets;
}

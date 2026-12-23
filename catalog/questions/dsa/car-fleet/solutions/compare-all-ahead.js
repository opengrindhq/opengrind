function carFleet(target, position, speed) {
  const n = position.length;
  let fleets = 0;
  for (let i = 0; i < n; i++) {
    const dist = target - position[i], spd = speed[i];
    let joins = false;
    for (let j = 0; j < n; j++) {
      const frontDist = target - position[j], frontSpeed = speed[j];
      // Car j is in front and arrives at or after car i: car i ends up in its fleet.
      if (position[j] > position[i] && frontDist * spd >= dist * frontSpeed) {
        joins = true;
        break;
      }
    }
    if (!joins) fleets++;
  }
  return fleets;
}

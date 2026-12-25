function bestClosingTime(customers) {
  let turnedAway = 0; // closing at hour 0 turns every customer away
  for (const c of customers) {
    if (c === "Y") turnedAway++;
  }
  let penalty = turnedAway;
  let best = penalty, bestHour = 0;
  for (let hour = 1; hour <= customers.length; hour++) {
    // Closing at `hour` instead of one hour earlier opens one more hour, and c says who came in it:
    // nobody costs 1 more, a customer costs 1 less.
    const c = customers[hour - 1];
    penalty += c === "N" ? 1 : -1;
    if (penalty < best) { // strictly lower, so a tie keeps the earlier hour
      best = penalty;
      bestHour = hour;
    }
  }
  return bestHour;
}

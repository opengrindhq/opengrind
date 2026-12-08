function bestClosingTime(customers) {
  // Closing at hour 0 costs one for each customer. Closing one hour later changes the penalty by
  // +1 for a quiet hour and -1 for an hour with a customer.
  let penalty = 0;
  for (const c of customers) {
    if (c === "Y") penalty++;
  }
  let best = penalty, bestHour = 0;
  for (let hour = 1; hour <= customers.length; hour++) {
    penalty += customers[hour - 1] === "N" ? 1 : -1;
    if (penalty < best) {
      best = penalty;
      bestHour = hour;
    }
  }
  return bestHour;
}

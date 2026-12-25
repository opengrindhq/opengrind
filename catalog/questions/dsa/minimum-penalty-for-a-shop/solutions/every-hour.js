function bestClosingTime(customers) {
  const n = customers.length;
  let best = n + 1, bestHour = 0; // n + 1 is more than any closing hour can cost
  for (let hour = 0; hour <= n; hour++) {
    let idle = 0; // open hours with no customer
    let turnedAway = 0; // closed hours with a customer
    for (let i = 0; i < n; i++) {
      if (i < hour && customers[i] === "N") idle++;
      else if (i >= hour && customers[i] === "Y") turnedAway++;
    }
    const penalty = idle + turnedAway;
    if (penalty < best) {
      best = penalty;
      bestHour = hour;
    }
  }
  return bestHour;
}

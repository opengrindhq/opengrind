function countSeniors(details) {
  let count = 0;
  for (const d of details) {
    // Positions 11 and 12 hold the two-digit age.
    const age = Number(d.slice(11, 13));
    if (age > 60) count++;
  }
  return count;
}

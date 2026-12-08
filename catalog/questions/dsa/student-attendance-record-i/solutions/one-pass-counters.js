function checkRecord(s) {
  let absences = 0;
  let lateRun = 0;
  for (const day of s) {
    if (day === "A") {
      absences++;
    }
    if (day === "L") {
      lateRun++;
      if (lateRun >= 3) {
        return false;
      }
    } else {
      lateRun = 0;
    }
  }
  return absences < 2;
}

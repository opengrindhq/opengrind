function checkRecord(s) {
  for (let day = 0; day < s.length; day++) {
    let absences = 0;
    for (let i = 0; i <= day; i++) {
      if (s[i] === "A") {
        absences++;
      }
    }
    if (absences >= 2) {
      return false;
    }
    const windowStart = Math.max(0, day - 2);
    const lastThree = s.slice(windowStart, day + 1);
    if (lastThree === "LLL") {
      return false;
    }
  }
  return true;
}

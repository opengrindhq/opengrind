function threeConsecutiveOdds(arr) {
  let run = 0;
  for (const x of arr) {
    if (x % 2 !== 0) {
      run++;
      if (run === 3) return true;
    } else {
      run = 0;
    }
  }
  return false;
}

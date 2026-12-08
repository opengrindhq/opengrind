function percentageLetter(s, letter) {
  let matches = 0;
  for (const c of s) {
    if (c === letter) matches++;
  }
  return Math.floor((matches * 100) / s.length);
}

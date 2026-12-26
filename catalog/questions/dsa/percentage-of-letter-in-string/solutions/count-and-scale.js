function percentageLetter(s, letter) {
  let matches = 0;
  for (const ch of s) {
    if (ch === letter) matches++;
  }
  const scaled = matches * 100;
  const percentage = Math.floor(scaled / s.length);
  return percentage;
}

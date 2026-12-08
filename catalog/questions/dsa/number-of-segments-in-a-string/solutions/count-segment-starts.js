function countSegments(s) {
  let count = 0;
  let previousIsSpace = true;
  for (const ch of s) {
    if (ch !== ' ' && previousIsSpace) {
      count++;
    }
    previousIsSpace = ch === ' ';
  }
  return count;
}

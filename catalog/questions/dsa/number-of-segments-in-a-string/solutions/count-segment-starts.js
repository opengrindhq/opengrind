function countSegments(s) {
  let count = 0;
  let previousIsSpace = true;  // as if a space stood before the string
  for (const ch of s) {
    if (ch !== ' ' && previousIsSpace) {
      count++;
    }
    previousIsSpace = ch === ' ';
  }
  return count;
}

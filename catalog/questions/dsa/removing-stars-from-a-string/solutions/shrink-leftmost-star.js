function removeStars(s) {
  const chars = s.split('');
  while (chars.includes('*')) {
    const i = chars.indexOf('*');
    // No star is left of i, so the letter just before it is still standing and is the one it cancels.
    const letter = i - 1;
    chars.splice(letter, 2);
  }
  return chars.join('');
}

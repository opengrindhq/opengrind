function countConsistentStrings(allowed, words) {
  let allowedBits = 0;
  for (const allowedLetter of allowed) allowedBits |= 1 << (allowedLetter.charCodeAt(0) - 97);
  let count = 0;
  for (const word of words) {
    let wordBits = 0;
    for (const letter of word) wordBits |= 1 << (letter.charCodeAt(0) - 97);
    const outside = wordBits & ~allowedBits;
    if (outside === 0) count++;
  }
  return count;
}

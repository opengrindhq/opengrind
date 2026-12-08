function countConsistentStrings(allowed, words) {
  let allowedBits = 0;
  for (const c of allowed) allowedBits |= 1 << (c.charCodeAt(0) - 97);
  let count = 0;
  for (const word of words) {
    let bits = 0;
    for (const c of word) bits |= 1 << (c.charCodeAt(0) - 97);
    if ((bits & ~allowedBits) === 0) count++;
  }
  return count;
}

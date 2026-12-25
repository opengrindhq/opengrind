function countConsistentStrings(allowed, words) {
  let count = 0;
  for (const word of words) {
    let good = true;
    for (const letter of word) {
      if (!allowed.includes(letter)) {
        good = false;
        break;
      }
    }
    if (good) count++;
  }
  return count;
}

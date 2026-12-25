function longestPalindrome(words) {
  const counts = new Map();
  for (const w of words) {
    counts.set(w, (counts.get(w) || 0) + 1);
  }
  let total = 0;
  let hasMiddle = false;
  for (const [word, copies] of counts) {
    const reverse = word[1] + word[0];
    const reverseCopies = counts.get(reverse) || 0;
    let pairs = 0;
    let spare = 0; // 1 when a copy is left that could stand in the middle
    if (word === reverse) {
      pairs = Math.floor(copies / 2);
      spare = copies % 2;
    } else if (word < reverse) { // count each pair at one of its two words only
      pairs = Math.min(copies, reverseCopies);
    }
    total += pairs * 4;
    if (spare === 1) {
      hasMiddle = true;
    }
  }
  return total + (hasMiddle ? 2 : 0);
}

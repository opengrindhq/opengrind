function validSubstringCount(word1, word2) {
  const need = new Array(26).fill(0);
  const have = new Array(26).fill(0);
  for (const ch of word2) need[ch.charCodeAt(0) - 97]++;
  let missing = word2.length;
  const n = word1.length;
  let total = 0;
  let right = 0;
  for (let left = 0; left < n; left++) {
    while (right < n && missing > 0) {
      const entering = word1.charCodeAt(right) - 97;
      if (have[entering] < need[entering]) missing--;
      have[entering]++;
      right++;
    }
    if (missing === 0) {
      const first = right - 1; // the first end that works from left; every later end works too
      const works = n - first;
      total += works;
    }
    const leaving = word1.charCodeAt(left) - 97;
    have[leaving]--;
    if (have[leaving] < need[leaving]) missing++;
  }
  return total;
}

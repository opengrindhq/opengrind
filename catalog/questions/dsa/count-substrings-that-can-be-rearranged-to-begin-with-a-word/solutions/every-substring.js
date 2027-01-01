function validSubstringCount(word1, word2) {
  const need = new Array(26).fill(0);
  for (const ch of word2) need[ch.charCodeAt(0) - 97]++;
  const n = word1.length;
  let total = 0;
  for (let start = 0; start < n; start++) {
    const have = new Array(26).fill(0); // the letters of word1[start..end]
    let missing = word2.length;
    let found = 0;
    for (let end = start; end < n; end++) {
      const ch = word1.charCodeAt(end) - 97;
      if (have[ch] < need[ch]) missing--;
      have[ch]++;
      if (missing === 0) found++;
    }
    total += found;
  }
  return total;
}

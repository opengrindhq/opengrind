function maxVowels(s, k) {
  const isVowel = (c) => 'aeiou'.includes(c);
  let best = 0;
  for (let start = 0; start + k <= s.length; start++) {
    let count = 0;  // every letter of this window, from scratch
    for (let j = start; j < start + k; j++) if (isVowel(s[j])) count++;
    best = Math.max(best, count);
  }
  return best;
}

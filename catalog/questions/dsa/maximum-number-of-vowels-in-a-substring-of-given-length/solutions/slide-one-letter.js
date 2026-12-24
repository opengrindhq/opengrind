function maxVowels(s, k) {
  const isVowel = (c) => 'aeiou'.includes(c);
  let count = 0;  // the first window, counted once
  for (let i = 0; i < k; i++) if (isVowel(s[i])) count++;
  let best = count;
  for (let i = k; i < s.length; i++) {
    const left = i - k;  // the letter that drops out of the window
    const entering = isVowel(s[i]) ? 1 : 0;
    const leaving = isVowel(s[left]) ? 1 : 0;
    count += entering - leaving;
    best = Math.max(best, count);
  }
  return best;
}

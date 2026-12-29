function possibleStringCount(word, k) {
  const MOD = 1000000007;
  // Each run may have been typed with 1 letter, 2 letters, and so on up to all it shows.
  let texts = [""];
  for (let i = 0; i < word.length; ) {
    let j = i;
    while (j < word.length && word[j] === word[i]) j++;
    const length = j - i;
    const longer = [];
    for (const start of texts) {
      for (let kept = 1; kept <= length; kept++) longer.push(start + word[i].repeat(kept));
    }
    texts = longer;
    i = j;
  }
  let count = 0;
  for (const text of texts) {
    const letters = text.length;
    if (letters >= k) count++;
  }
  return count % MOD;
}

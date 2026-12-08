function canMakePaliQueries(s, queries) {
  // masks[i] has bit c set when letter c has an odd count in s[0..i-1].
  const masks = [0];
  for (let i = 0; i < s.length; i++) masks.push(masks[i] ^ (1 << (s.charCodeAt(i) - 97)));
  return queries.map(([left, right, k]) => {
    let x = masks[right + 1] ^ masks[left];
    let odd = 0;
    for (; x; x &= x - 1) odd++;
    return Math.floor(odd / 2) <= k;
  });
}

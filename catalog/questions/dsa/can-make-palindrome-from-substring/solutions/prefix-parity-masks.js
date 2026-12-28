function canMakePaliQueries(s, queries) {
  // masks[i] has one bit for each letter: 1 when that letter is odd among the first i letters.
  const masks = [0];
  for (let i = 0; i < s.length; i++) {
    const bit = 1 << (s.charCodeAt(i) - 97);
    masks.push(masks[i] ^ bit);
  }
  const answer = [];
  for (const [left, right, k] of queries) {
    const before = masks[left];
    const through = masks[right + 1];
    const differ = before ^ through;
    let odd = 0;
    for (let bits = differ; bits; bits &= bits - 1) odd++;
    const changes = Math.floor(odd / 2);
    answer.push(changes <= k);
  }
  return answer;
}

function canMakePaliQueries(s, queries) {
  const answer = [];
  for (const [left, right, k] of queries) {
    const counts = new Array(26).fill(0);
    for (let i = left; i <= right; i++) counts[s.charCodeAt(i) - 97]++;
    let odd = 0;
    for (const count of counts) odd += count % 2;
    const changes = Math.floor(odd / 2);
    answer.push(changes <= k);
  }
  return answer;
}

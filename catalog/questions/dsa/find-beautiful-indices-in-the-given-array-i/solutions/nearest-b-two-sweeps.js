function beautifulIndices(s, a, b, k) {
  const n = s.length;
  const FAR = 1e9;
  const gap = new Array(n).fill(FAR);
  let last = -FAR;
  for (let j = 0; j < n; j++) {
    if (s.startsWith(b, j)) last = j;
    gap[j] = j - last;
  }
  let next = FAR;
  for (let j = n - 1; j >= 0; j--) {
    if (s.startsWith(b, j)) next = j;
    gap[j] = Math.min(gap[j], next - j);
  }
  const answer = [];
  for (let i = 0; i + a.length <= n; i++) {
    if (gap[i] <= k && s.startsWith(a, i)) answer.push(i);
  }
  return answer;
}

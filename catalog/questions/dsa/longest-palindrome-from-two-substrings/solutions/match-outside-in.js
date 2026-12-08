// starts[i]: longest palindrome beginning at i. ends[j + 1]: longest palindrome ending at j.
function palindromeReach(word) {
  const n = word.length;
  const starts = new Array(n + 1).fill(0);
  const ends = new Array(n + 1).fill(0);
  for (let centre = 0; centre < 2 * n - 1; centre++) {
    let left = Math.floor(centre / 2);
    let right = Math.floor((centre + 1) / 2);
    while (left >= 0 && right < n && word[left] === word[right]) {
      const length = right - left + 1;
      starts[left] = Math.max(starts[left], length);
      ends[right + 1] = Math.max(ends[right + 1], length);
      left--;
      right++;
    }
  }
  return [starts, ends];
}

function longestJoinedPalindrome(s, t) {
  const n = s.length;
  const m = t.length;
  const [startsS] = palindromeReach(s);
  const [, endsT] = palindromeReach(t);
  let best = 0;
  for (const v of startsS) best = Math.max(best, v);
  for (const v of endsT) best = Math.max(best, v);

  const fromT = [];
  for (let e = 0; e < m; e++) {
    const top = Math.min(n, e + 1);
    const row = [0];
    for (let p = 1; p <= top; p++) {
      row.push(Math.max(row[p - 1], 2 * p + endsT[e - p + 1]));
    }
    fromT.push(row);
  }

  let run = new Array(m + 1).fill(0);
  for (let i = n - 1; i >= 0; i--) {
    const topS = Math.min(m, n - i);
    const fromS = [0];
    for (let q = 1; q <= topS; q++) {
      fromS.push(Math.max(fromS[q - 1], 2 * q + startsS[i + q]));
    }
    const nxt = new Array(m + 1).fill(0);
    for (let e = 0; e < m; e++) {
      if (s[i] === t[e]) {
        const length = run[e] + 1;
        nxt[e + 1] = length;
        best = Math.max(best, fromT[e][length], fromS[length]);
      }
    }
    run = nxt;
  }
  return best;
}

/**
 * @param {string} s
 * @return {number}
 */
function longestPalindromeSubseq(s) {
  const n = s.length;
  let best = 0;
  // Each bit of mask says whether that letter of s is kept.
  for (let mask = 0; mask < 2 ** n; mask++) {
    const picked = [];
    let kept = "";
    for (let i = 0; i < n; i++) {
      if (Math.floor(mask / 2 ** i) % 2 === 1) {
        picked.push(i);
        kept += s[i];
      }
    }
    const backwards = kept.split("").reverse().join("");
    if (kept === backwards && kept.length > best) {
      best = kept.length;
    }
  }
  return best;
}

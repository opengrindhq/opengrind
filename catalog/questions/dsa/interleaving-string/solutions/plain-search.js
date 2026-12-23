function isInterleave(s1, s2, s3) {
  if (s1.length + s2.length !== s3.length) return false;

  // With i letters of s1 and j letters of s2 used, can the letters left make the rest of s3?
  function search(i, j) {
    const k = i + j;
    if (k === s3.length) return true;
    const letter = s3[k];
    let source;
    let fits = false;
    if (i < s1.length && s1[i] === letter) {
      source = 's1';
      fits = search(i + 1, j);
    }
    if (!fits && j < s2.length && s2[j] === letter) {
      source = 's2';
      fits = search(i, j + 1);
    }
    return fits;
  }

  const answer = search(0, 0);
  return answer;
}

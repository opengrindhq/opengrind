function canMakeSubsequence(str1, str2) {
  let j = 0;
  for (const c of str1) {
    if (j === str2.length) break;
    const bumped = c === "z" ? "a" : String.fromCharCode(c.charCodeAt(0) + 1);
    if (str2[j] === c || str2[j] === bumped) j++;
  }
  return j === str2.length;
}

function sortString(s) {
  const counts = new Array(26).fill(0);
  for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
  const result = [];
  while (result.length < s.length) {
    for (let i = 0; i < 26; i++) {
      if (counts[i] > 0) {
        const letter = String.fromCharCode(97 + i);
        result.push(letter);
        counts[i]--;
      }
    }
    for (let i = 25; i >= 0; i--) {
      if (counts[i] > 0) {
        const letter = String.fromCharCode(97 + i);
        result.push(letter);
        counts[i]--;
      }
    }
  }
  return result.join("");
}

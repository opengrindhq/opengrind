function findAnagrams(s, p) {
  const size = p.length, n = s.length;
  const need = new Array(26).fill(0); // how many of each letter p has
  for (const ch of p) need[ch.charCodeAt(0) - 97]++;
  const result = [];
  for (let start = 0; start <= n - size; start++) {
    const have = new Array(26).fill(0); // how many of each letter the stretch has
    for (let place = start; place < start + size; place++) have[s.charCodeAt(place) - 97]++;
    if (have.every((count, letter) => count === need[letter])) result.push(start);
  }
  return result;
}

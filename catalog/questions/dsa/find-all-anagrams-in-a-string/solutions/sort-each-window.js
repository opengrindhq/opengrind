function findAnagrams(s, p) {
  const size = p.length, n = s.length;
  const target = p.split("").sort().join("");
  const result = [];
  for (let start = 0; start <= n - size; start++) {
    const stretch = s.slice(start, start + size).split("").sort().join("");
    if (stretch === target) result.push(start);
  }
  return result;
}

function removeDuplicates(s, k) {
  const letters = [];
  const counts = [];
  for (const ch of s) {
    const last = letters.length - 1;
    if (last >= 0 && letters[last] === ch) {
      counts[last] += 1;
      if (counts[last] === k) {
        letters.pop();
        counts.pop();
      }
    } else {
      letters.push(ch);
      counts.push(1);
    }
  }
  return letters.map((c, i) => c.repeat(counts[i])).join('');
}

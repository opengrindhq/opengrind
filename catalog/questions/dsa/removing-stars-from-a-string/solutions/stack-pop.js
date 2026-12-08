function removeStars(s) {
  const kept = [];
  for (const ch of s) {
    if (ch === '*') {
      kept.pop();
    } else {
      kept.push(ch);
    }
  }
  return kept.join('');
}

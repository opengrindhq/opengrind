function countWords(s) {
  const counts = new Map();
  for (const word of s.split(" ")) {
    if (word === "") continue; // runs of spaces leave empty pieces
    counts.set(word, (counts.get(word) || 0) + 1);
  }
  return [...counts].map(([word, n]) => `${word} ${n}`);
}

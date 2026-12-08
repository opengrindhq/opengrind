function longestWord(words) {
  const sorted = [...words].sort();
  const buildable = new Set();
  let best = "";
  for (const word of sorted) {
    if (word.length === 1 || buildable.has(word.slice(0, -1))) {
      buildable.add(word);
      if (word.length > best.length) best = word;
    }
  }
  return best;
}

function longestWord(words) {
  const ordered = [...words].sort();  // every prefix now comes before the words that extend it
  const buildable = new Set();
  let best = "";
  for (const word of ordered) {
    const shorter = word.slice(0, -1);
    if (word.length === 1 || buildable.has(shorter)) {
      buildable.add(word);
      if (word.length > best.length) best = word;
    }
  }
  return best;
}

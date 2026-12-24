function longestWord(words) {
  let best = "";
  for (const word of words) {
    const prefixes = [];
    for (let k = 1; k < word.length; k++) prefixes.push(word.slice(0, k));
    const built = prefixes.every((prefix) => words.includes(prefix));
    if (built && (word.length > best.length || (word.length === best.length && word < best))) best = word;
  }
  return best;
}

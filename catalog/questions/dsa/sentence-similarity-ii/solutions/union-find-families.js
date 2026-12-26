/**
 * @param {string[]} sentence1
 * @param {string[]} sentence2
 * @param {string[][]} similarPairs
 * @return {boolean}
 */
function areSentencesSimilar(sentence1, sentence2, similarPairs) {
  if (sentence1.length !== sentence2.length) return false;
  const parent = new Map();
  const find = (word) => {
    if (!parent.has(word)) parent.set(word, word); // a new word is a family of its own
    while (parent.get(word) !== word) {
      parent.set(word, parent.get(parent.get(word))); // halve the path as we go
      word = parent.get(word);
    }
    return word;
  };
  for (const [x, y] of similarPairs) {
    const rootX = find(x), rootY = find(y);
    parent.set(rootX, rootY);
  }
  for (let i = 0; i < sentence1.length; i++) {
    const a = sentence1[i], b = sentence2[i];
    if (a === b) continue;
    const rootA = find(a), rootB = find(b);
    if (rootA !== rootB) return false;
  }
  return true;
}

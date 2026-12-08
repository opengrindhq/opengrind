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
    if (!parent.has(word)) parent.set(word, word);
    let w = word;
    while (parent.get(w) !== w) {
      parent.set(w, parent.get(parent.get(w)));
      w = parent.get(w);
    }
    return w;
  };
  for (const [x, y] of similarPairs) {
    const rx = find(x);
    const ry = find(y);
    parent.set(rx, ry);
  }
  for (let i = 0; i < sentence1.length; i++) {
    if (sentence1[i] !== sentence2[i] && find(sentence1[i]) !== find(sentence2[i])) return false;
  }
  return true;
}

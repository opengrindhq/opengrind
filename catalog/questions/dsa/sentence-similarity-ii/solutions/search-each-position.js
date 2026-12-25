/**
 * @param {string[]} sentence1
 * @param {string[]} sentence2
 * @param {string[][]} similarPairs
 * @return {boolean}
 */
function areSentencesSimilar(sentence1, sentence2, similarPairs) {
  if (sentence1.length !== sentence2.length) return false;
  const links = new Map();
  const link = (from, to) => {
    if (!links.has(from)) links.set(from, []);
    links.get(from).push(to);
  };
  for (const [x, y] of similarPairs) {
    link(x, y);
    link(y, x);
  }
  for (let i = 0; i < sentence1.length; i++) {
    const a = sentence1[i], b = sentence2[i];
    const seen = new Set([a]); // every position starts its search again
    const toFollow = [a];
    while (toFollow.length > 0 && !seen.has(b)) {
      const word = toFollow.pop();
      for (const near of links.get(word) ?? []) {
        if (!seen.has(near)) {
          seen.add(near);
          toFollow.push(near);
        }
      }
    }
    if (!seen.has(b)) return false;
  }
  return true;
}

function stringIndices(wordsContainer, wordsQuery) {
  let total = 1;
  for (const word of wordsContainer) total += word.length;
  const child = new Int32Array(total * 26).fill(-1);
  const best = new Int32Array(total).fill(-1);
  let nodes = 1;
  for (let index = 0; index < wordsContainer.length; index++) {
    const word = wordsContainer[index];
    let node = 0;
    for (let p = -1; p < word.length; p++) {
      if (p >= 0) {
        const c = word.charCodeAt(word.length - 1 - p) - 97;
        if (child[node * 26 + c] === -1) child[node * 26 + c] = nodes++;
        node = child[node * 26 + c];
      }
      // Words arrive in index order, so a tie on length keeps the earlier word.
      if (best[node] === -1 || word.length < wordsContainer[best[node]].length) best[node] = index;
    }
  }
  const answers = [];
  for (const query of wordsQuery) {
    let node = 0;
    for (let p = query.length - 1; p >= 0; p--) {
      const next = child[node * 26 + query.charCodeAt(p) - 97];
      if (next === -1) break;
      node = next;
    }
    answers.push(best[node]);
  }
  return answers;
}

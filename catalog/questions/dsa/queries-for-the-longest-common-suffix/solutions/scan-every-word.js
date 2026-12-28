function stringIndices(wordsContainer, wordsQuery) {
  const answers = [];
  for (const query of wordsQuery) {
    let bestIndex = -1;
    let bestShared = -1;
    let bestLength = 0;
    for (let index = 0; index < wordsContainer.length; index++) {
      const word = wordsContainer[index];
      const length = word.length;
      let shared = 0;
      while (shared < length && shared < query.length
        && word[length - 1 - shared] === query[query.length - 1 - shared]) {
        shared++;
      }
      if (shared > bestShared || (shared === bestShared && length < bestLength)) {
        bestIndex = index;
        bestShared = shared;
        bestLength = length;
      }
    }
    answers.push(bestIndex);
  }
  return answers;
}

function ladderLength(beginWord, endWord, wordList) {
  const unvisited = new Set(wordList);
  if (!unvisited.has(endWord)) return 0;
  unvisited.delete(beginWord);
  const queue = [[beginWord, 1]];
  let head = 0;
  while (head < queue.length) {
    const [word, steps] = queue[head++];
    if (word === endWord) return steps;
    for (let i = 0; i < word.length; i++) {
      for (let code = 97; code <= 122; code++) {
        const candidate = word.slice(0, i) + String.fromCharCode(code) + word.slice(i + 1);
        if (unvisited.delete(candidate)) queue.push([candidate, steps + 1]);
      }
    }
  }
  return 0;
}

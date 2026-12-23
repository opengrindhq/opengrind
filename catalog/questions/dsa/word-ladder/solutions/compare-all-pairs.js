function oneApart(a, b) {
  let differ = 0;
  for (let k = 0; k < a.length; k++) {
    if (a[k] !== b[k]) differ++;
  }
  return differ === 1;
}

function ladderLength(beginWord, endWord, wordList) {
  if (!wordList.includes(endWord)) return 0;
  const words = [beginWord, ...wordList.filter((w) => w !== beginWord)];
  const count = words.length;
  const links = Array.from({ length: count }, () => []);
  for (let i = 0; i < count; i++) {
    for (let j = i + 1; j < count; j++) {
      if (oneApart(words[i], words[j])) {
        links[i].push(j);
        links[j].push(i);
      }
    }
  }
  const target = words.indexOf(endWord);
  const steps = new Array(count).fill(0);
  steps[0] = 1;
  const queue = [0];
  let head = 0;
  while (head < queue.length) {
    const at = queue[head++];
    if (at === target) return steps[at];
    for (const nxt of links[at]) {
      if (steps[nxt] === 0) {
        steps[nxt] = steps[at] + 1;
        queue.push(nxt);
      }
    }
  }
  return 0;
}

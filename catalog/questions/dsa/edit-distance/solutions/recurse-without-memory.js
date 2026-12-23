function minDistance(word1, word2) {
  // The fewest changes that turn word1 from letter i on into word2 from letter j on.
  function go(i, j) {
    let move, fewest;
    if (i === word1.length) {
      fewest = word2.length - j; // add every letter still wanted
    } else if (j === word2.length) {
      fewest = word1.length - i; // remove every letter still there
    } else if (word1[i] === word2[j]) {
      move = "keep";
      fewest = go(i + 1, j + 1);
    } else {
      move = "remove";
      const remove = go(i + 1, j);
      move = "add";
      const add = go(i, j + 1);
      move = "swap";
      const swap = go(i + 1, j + 1);
      fewest = 1 + Math.min(remove, add, swap);
    }
    return fewest;
  }

  const answer = go(0, 0);
  return answer;
}

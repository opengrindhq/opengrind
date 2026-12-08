function stringMatching(words) {
  const result = [];
  words.forEach((word, i) => {
    if (words.some((other, j) => i !== j && other.includes(word))) result.push(word);
  });
  return result;
}

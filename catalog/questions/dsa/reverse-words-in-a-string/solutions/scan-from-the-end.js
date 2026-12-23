function reverseWords(s) {
  const words = [];
  let i = s.length - 1;
  while (i >= 0) {
    if (s[i] === " ") {
      i--;
      continue;
    }
    let j = i;
    while (j >= 0 && s[j] !== " ") {
      j--;
    }
    const start = j + 1; // j stopped on the space before the word, or at -1
    const word = s.slice(start, i + 1);
    words.push(word);
    i = j;
  }
  return words.join(" ");
}

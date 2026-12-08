function isCircularSentence(sentence) {
  // The wrap-around link between the last and first letters is not beside a space.
  if (sentence[0] !== sentence[sentence.length - 1]) return false;
  // The sentence has no leading or trailing spaces, so every space has a letter on each side.
  for (let i = 0; i < sentence.length; i++) {
    if (sentence[i] === " " && sentence[i - 1] !== sentence[i + 1]) return false;
  }
  return true;
}

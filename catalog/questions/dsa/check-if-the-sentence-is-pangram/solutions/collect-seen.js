function checkIfPangram(sentence) {
  const seen = new Set();
  for (const letter of sentence) {
    seen.add(letter);
    if (seen.size === 26) {
      return true;
    }
  }
  return false;
}

function checkIfPangram(sentence) {
  for (const letter of "abcdefghijklmnopqrstuvwxyz") {
    if (!sentence.includes(letter)) {
      return false;
    }
  }
  return true;
}

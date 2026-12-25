function isCircularSentence(sentence) {
  // The wrap link joins the last word back to the first. No space marks it.
  const last = sentence[sentence.length - 1], first = sentence[0];
  if (last !== first) return false;
  // Every other link is at a space. The sentence never starts or ends with one, so both neighbours are letters.
  for (let i = 0; i < sentence.length; i++) {
    if (sentence[i] === " ") {
      const before = sentence[i - 1], after = sentence[i + 1];
      if (before !== after) return false;
    }
  }
  return true;
}

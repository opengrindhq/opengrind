function canFormPalindrome(s) {
  const unpaired = new Set();
  for (const ch of s) {
    if (unpaired.has(ch)) {
      unpaired.delete(ch);
    } else {
      unpaired.add(ch);
    }
  }
  return unpaired.size <= 1;
}

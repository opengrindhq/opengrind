function doesAliceWin(s) {
  for (const letter of s) {
    if ("aeiou".includes(letter)) return true;
  }
  return false;
}

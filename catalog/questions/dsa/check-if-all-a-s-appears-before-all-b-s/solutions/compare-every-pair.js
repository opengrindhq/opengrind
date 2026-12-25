function checkString(s) {
  for (let i = 0; i < s.length; i++) {
    for (let j = i + 1; j < s.length; j++) {
      if (s[i] === 'b' && s[j] === 'a') {
        return false;
      }
    }
  }
  return true;
}

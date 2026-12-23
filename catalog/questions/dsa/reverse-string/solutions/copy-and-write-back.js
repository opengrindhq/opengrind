function reverseString(s) {
  const backwards = s.slice().reverse();
  for (let i = 0; i < s.length; i++) s[i] = backwards[i];
}

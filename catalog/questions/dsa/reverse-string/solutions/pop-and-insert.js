function reverseString(s) {
  for (let i = 1; i < s.length; i++) {
    const ch = s[i];
    // Every character before place i shifts one place right.
    for (let j = i; j > 0; j--) s[j] = s[j - 1];
    s[0] = ch;
  }
}

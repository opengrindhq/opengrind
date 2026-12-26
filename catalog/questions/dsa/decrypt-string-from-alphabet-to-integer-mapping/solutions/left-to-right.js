function freqAlphabets(s) {
  const out = [];
  let i = 0;
  while (i < s.length) {
    // The character two places ahead, or nothing past the end of the string.
    const ahead = i + 2 < s.length ? s[i + 2] : '';
    let used;
    if (ahead === '#') {
      const number = Number(s.slice(i, i + 2));
      const letter = String.fromCharCode(96 + number);
      out.push(letter);
      used = 3;
    } else {
      const number = Number(s[i]);
      const letter = String.fromCharCode(96 + number);
      out.push(letter);
      used = 1;
    }
    i += used;
  }
  return out.join('');
}

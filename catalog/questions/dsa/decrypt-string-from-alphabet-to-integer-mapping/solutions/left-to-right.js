function freqAlphabets(s) {
  const out = [];
  let i = 0;
  while (i < s.length) {
    if (i + 2 < s.length && s[i + 2] === '#') {
      const code = Number(s.slice(i, i + 2));
      out.push(String.fromCharCode(96 + code));
      i += 3;
    } else {
      out.push(String.fromCharCode(96 + Number(s[i])));
      i += 1;
    }
  }
  return out.join('');
}

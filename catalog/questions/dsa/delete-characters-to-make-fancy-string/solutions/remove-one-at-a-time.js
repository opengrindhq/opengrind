function makeFancyString(s) {
  while (true) {
    let deleted = false;
    for (let i = 0; i + 2 < s.length; i++) {
      if (s[i] === s[i + 1] && s[i + 1] === s[i + 2]) {
        s = s.slice(0, i) + s.slice(i + 1);
        deleted = true;
        break;
      }
    }
    if (!deleted) {
      return s;
    }
  }
}

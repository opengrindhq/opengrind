function minInsertions(s) {
  let text = s;
  let added = 0;
  while (true) {
    // Find the first place the text breaks the rule, fix it, and scan again from the start.
    let opens = 0;
    let i = 0;
    let pos = -1;
    let ch = "";
    while (i < text.length) {
      if (text[i] === "(") {
        opens++;
        i++;
      } else if (i + 1 < text.length && text[i + 1] === ")") {
        if (opens === 0) {
          pos = i;
          ch = "(";
          break;
        }
        opens--;
        i += 2;
      } else {
        pos = i + 1;
        ch = ")";
        break;
      }
    }
    if (pos === -1) return added + 2 * opens;
    text = text.slice(0, pos) + ch + text.slice(pos);
    added++;
  }
}

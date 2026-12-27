function evaluate(s, knowledge) {
  const values = new Map(knowledge);
  const parts = [];
  let i = 0;
  while (i < s.length) {
    const ch = s[i];
    if (ch === "(") {
      const close = s.indexOf(")", i);
      const key = s.slice(i + 1, close);
      parts.push(values.has(key) ? values.get(key) : "?");
      i = close + 1;
    } else {
      parts.push(ch);
      i += 1;
    }
  }
  return parts.join("");
}

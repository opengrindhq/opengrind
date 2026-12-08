function evaluate(s, knowledge) {
  const values = new Map(knowledge);
  const out = [];
  let i = 0;
  while (i < s.length) {
    if (s[i] === "(") {
      const close = s.indexOf(")", i);
      const key = s.slice(i + 1, close);
      out.push(values.has(key) ? values.get(key) : "?");
      i = close + 1;
    } else {
      out.push(s[i]);
      i += 1;
    }
  }
  return out.join("");
}

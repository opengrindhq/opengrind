function evaluate(s, knowledge) {
  for (const [key, value] of knowledge) {
    const pair = "(" + key + ")";
    s = s.replaceAll(pair, value);
  }
  s = s.replace(/\([a-z]+\)/g, "?");
  return s;
}

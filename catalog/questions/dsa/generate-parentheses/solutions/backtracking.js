function generateParenthesis(n) {
  const result = [];
  function build(current, opened, closed) {
    if (current.length === 2 * n) {
      result.push(current);
      return;
    }
    if (opened < n) build(current + "(", opened + 1, closed);
    if (closed < opened) build(current + ")", opened, closed + 1);
  }
  build("", 0, 0);
  return result;
}

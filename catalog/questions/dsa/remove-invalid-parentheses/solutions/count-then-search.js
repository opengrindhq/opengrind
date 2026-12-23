/**
 * @param {string} s
 * @return {string[]}
 */
function removeInvalidParentheses(s) {
  let extraOpen = 0;
  let extraClose = 0;
  for (const ch of s) {
    if (ch === "(") {
      extraOpen++;
    } else if (ch === ")") {
      if (extraOpen > 0) extraOpen--;
      else extraClose++;
    }
  }
  const found = new Set();
  const kept = [];
  const walk = (i, dropOpen, dropClose, depth) => {
    if (i === s.length) {
      const built = kept.join("");
      if (dropOpen === 0 && dropClose === 0 && depth === 0) found.add(built);
      return;
    }
    const c = s[i];
    if (c !== "(" && c !== ")") {
      kept.push(c);
      walk(i + 1, dropOpen, dropClose, depth);
      kept.pop();
      return;
    }
    if (c === "(" && dropOpen > 0) walk(i + 1, dropOpen - 1, dropClose, depth);
    if (c === ")" && dropClose > 0) walk(i + 1, dropOpen, dropClose - 1, depth);
    if (c === "(") {
      kept.push(c);
      walk(i + 1, dropOpen, dropClose, depth + 1);
      kept.pop();
    } else if (depth > 0) {
      kept.push(c);
      walk(i + 1, dropOpen, dropClose, depth - 1);
      kept.pop();
    }
  };
  walk(0, extraOpen, extraClose, 0);
  return [...found];
}

function isValid(code) {
  const stack = [];
  let closed = false;
  let i = 0;
  const n = code.length;
  while (i < n) {
    if (stack.length === 0 && (closed || code[i] !== "<")) return false;
    if (code[i] !== "<") {
      i++;
      continue;
    }
    if (code.startsWith("<![CDATA[", i)) {
      if (stack.length === 0) return false;
      const end = code.indexOf("]]>", i + 9);
      if (end < 0) return false;
      i = end + 3;
    } else if (code.startsWith("</", i)) {
      const end = code.indexOf(">", i);
      if (end < 0 || stack.length === 0 || stack[stack.length - 1] !== code.slice(i + 2, end)) return false;
      stack.pop();
      if (stack.length === 0) closed = true;
      i = end + 1;
    } else {
      const end = code.indexOf(">", i);
      if (end < 0) return false;
      const name = code.slice(i + 1, end);
      if (!/^[A-Z]{1,9}$/.test(name)) return false;
      stack.push(name);
      i = end + 1;
    }
  }
  return closed && stack.length === 0;
}

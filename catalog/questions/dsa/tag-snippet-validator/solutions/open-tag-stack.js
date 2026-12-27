function isValid(code) {
  const stack = []; // names of the tags still open, newest last
  let closed = false; // has the outer tag pair ended?
  let i = 0;
  const n = code.length;
  while (i < n) {
    let end = i; // the last character of the piece that starts at i
    if (stack.length === 0 && (closed || code[i] !== "<")) return false;
    if (code[i] !== "<") {
      i++;
      continue;
    }
    if (code.startsWith("<![CDATA[", i)) {
      if (stack.length === 0) return false;
      const marker = code.indexOf("]]>", i + 9);
      if (marker < 0) return false;
      end = marker + 2; // everything up to the first ]]> is plain text
      i = end + 1;
    } else if (code.startsWith("</", i)) {
      end = code.indexOf(">", i);
      if (end < 0 || stack.length === 0) return false;
      const name = code.slice(i + 2, end);
      if (name !== stack[stack.length - 1]) return false; // only the newest open tag may close
      stack.pop();
      if (stack.length === 0) closed = true;
      i = end + 1;
    } else {
      end = code.indexOf(">", i);
      if (end < 0) return false;
      const name = code.slice(i + 1, end);
      if (!/^[A-Z]{1,9}$/.test(name)) return false;
      stack.push(name);
      i = end + 1;
    }
  }
  return closed && stack.length === 0;
}

function compress(chars) {
  const out = [];
  let start = 0;
  while (start < chars.length) {
    const ch = chars[start];
    let end = start;
    while (end < chars.length && chars[end] === ch) end++;
    const length = end - start;
    out.push(ch);
    if (length > 1) out.push(...String(length));
    start = end;
  }
  return out;
}

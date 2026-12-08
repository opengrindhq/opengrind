function finalString(s) {
  const text = [];
  let flipped = false;
  for (const c of s) {
    if (c === 'i') {
      flipped = !flipped;
    } else if (flipped) {
      text.unshift(c);
    } else {
      text.push(c);
    }
  }
  if (flipped) {
    text.reverse();
  }
  return text.join('');
}

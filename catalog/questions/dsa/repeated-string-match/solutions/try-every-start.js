function repeatedStringMatch(a, b) {
  for (let start = 0; start < a.length; start++) {
    let matched = 0;
    while (matched < b.length && b[matched] === a[(start + matched) % a.length]) matched++;
    if (matched === b.length) {
      const copies = Math.ceil((start + b.length) / a.length);
      return copies;
    }
  }
  return -1;
}

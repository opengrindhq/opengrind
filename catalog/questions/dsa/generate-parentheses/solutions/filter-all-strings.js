function generateParenthesis(n) {
  const result = [];
  for (let mask = 0; mask < 1 << (2 * n); mask++) {
    // Each bit of mask picks one character: 0 is an opening, 1 is a closing.
    let current = "";
    for (let i = 0; i < 2 * n; i++) {
      current += ((mask >> i) & 1) === 0 ? "(" : ")";
    }
    let balance = 0; // openings read so far, minus closings
    let valid = true;
    for (let at = 0; at < 2 * n; at++) {
      balance += current[at] === "(" ? 1 : -1;
      if (balance < 0) {
        valid = false; // this closing has no opening before it
        break;
      }
    }
    if (valid && balance === 0) result.push(current);
  }
  return result;
}

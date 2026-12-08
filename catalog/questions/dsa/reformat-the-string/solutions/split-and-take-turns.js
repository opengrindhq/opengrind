function reformat(s) {
  let letters = [];
  let digits = [];
  for (const c of s) {
    if (c >= '0' && c <= '9') {
      digits.push(c);
    } else {
      letters.push(c);
    }
  }
  if (Math.abs(letters.length - digits.length) > 1) {
    return "";
  }
  if (letters.length < digits.length) {
    [letters, digits] = [digits, letters];
  }
  let out = "";
  for (let i = 0; i < letters.length; i++) {
    out += letters[i];
    if (i < digits.length) {
      out += digits[i];
    }
  }
  return out;
}

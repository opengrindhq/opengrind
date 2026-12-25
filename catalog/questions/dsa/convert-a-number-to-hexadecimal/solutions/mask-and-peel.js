function toHex(num) {
  if (num === 0) return "0";
  // >>> 0 reads the same 32 bits as a positive number.
  let pattern = num >>> 0;
  let digits = "";
  while (pattern > 0) {
    const value = pattern % 16; // left over once the full sixteens are taken out
    const digit = "0123456789abcdef"[value];
    digits = digit + digits; // in front, so nothing needs turning around
    pattern = Math.floor(pattern / 16); // the full sixteens hold all the other digits
  }
  return digits;
}

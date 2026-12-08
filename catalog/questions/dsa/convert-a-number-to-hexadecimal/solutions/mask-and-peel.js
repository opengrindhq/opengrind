function toHex(num) {
  if (num === 0) return "0";
  // The unsigned conversion gives the 32-bit pattern of a negative number.
  let bits = num >>> 0;
  let digits = "";
  while (bits > 0) {
    digits = "0123456789abcdef"[bits % 16] + digits;
    bits = Math.floor(bits / 16);
  }
  return digits;
}

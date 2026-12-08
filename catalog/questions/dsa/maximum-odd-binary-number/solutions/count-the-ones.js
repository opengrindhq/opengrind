function maximumOddBinaryNumber(s) {
  let ones = 0;
  for (const c of s) {
    if (c === "1") ones++;
  }
  const zeros = s.length - ones;
  // One 1 must close the number to keep it odd. The rest of the 1s lead, then the zeros.
  return "1".repeat(ones - 1) + "0".repeat(zeros) + "1";
}

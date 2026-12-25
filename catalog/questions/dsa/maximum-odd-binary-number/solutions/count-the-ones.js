function maximumOddBinaryNumber(s) {
  let ones = 0;
  for (const bit of s) {
    if (bit === "1") ones++;
  }
  const zeros = s.length - ones;
  // One 1 must close the number to keep it odd. The rest of the 1s lead, then the zeros.
  const answer = "1".repeat(ones - 1) + "0".repeat(zeros) + "1";
  return answer;
}

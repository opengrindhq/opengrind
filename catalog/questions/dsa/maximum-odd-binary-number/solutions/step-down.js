function maximumOddBinaryNumber(s) {
  const n = s.length;
  const ones = countOnes(s);
  const bits = Array(n).fill("1"); // the largest number with n bits, and it is odd
  while (true) {
    const count = countOnes(bits);
    if (count === ones) return bits.join("");
    // Step down to the next odd number: the last bit stays 1, and the bits before it go down by one.
    let i = n - 2;
    while (bits[i] === "0") {
      bits[i] = "1";
      i--;
    }
    bits[i] = "0";
  }
}

function countOnes(bits) {
  let count = 0;
  for (const bit of bits) {
    if (bit === "1") count++;
  }
  return count;
}

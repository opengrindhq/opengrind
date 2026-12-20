function reverseBits(n) {
    const bits = n.toString(2).padStart(32, "0");  // n as 32 binary digits, leading zeros kept, highest bit first
    const flipped = bits.split("").reverse().join("");  // the same digits in the opposite order
    const result = parseInt(flipped, 2);
    return result;
}

function swapNibbles(n) {
    const left = n & 0xF0F0F0F0;  // the left digit of each pair, every other digit cleared to 0
    const leftMoved = left >>> 4;  // >>> fills with zeros, even when the top bit is 1
    const right = n & 0x0F0F0F0F;  // the right digit of each pair, every other digit cleared to 0
    const rightMoved = right << 4;
    const result = (leftMoved | rightMoved) >>> 0;  // >>> 0 reads the 32 bits as an unsigned number
    return result;
}

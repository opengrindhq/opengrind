function maximumBinaryString(binary) {
    let firstZero = -1;
    let zeros = 0;
    let lone = -1;
    for (let i = 0; i < binary.length; i++) {
        if (binary[i] === "0") {
            if (firstZero === -1) {
                firstZero = i;
            }
            zeros++;
            // Every zero so far but one can become a one. The one left over ends at this index.
            lone = firstZero + zeros - 1;
        }
    }
    if (firstZero === -1) {
        return binary;
    }
    return "1".repeat(lone) + "0" + "1".repeat(binary.length - lone - 1);
}

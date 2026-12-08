function maximumBinaryString(binary) {
    const firstZero = binary.indexOf("0");
    if (firstZero === -1) {
        return binary;
    }
    const zeros = binary.split("0").length - 1;
    const lone = firstZero + zeros - 1;
    return "1".repeat(lone) + "0" + "1".repeat(binary.length - lone - 1);
}

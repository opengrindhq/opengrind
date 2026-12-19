function hammingWeight(n) {
    const binary = n.toString(2);
    return binary.split("1").length - 1;
}

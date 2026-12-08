function copyBits(n) {
    const low = n & 0x3FF;
    return (n & ~(0x3FF << 10)) | (low << 10);
}

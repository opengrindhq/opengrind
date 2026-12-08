function reverseBytes(x) {
    let value = BigInt(x);
    let result = 0n;
    for (let i = 0; i < 8; i++) {
        result = (result << 8n) | (value & 0xFFn);
        value >>= 8n;
    }
    return result.toString();
}

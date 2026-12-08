function isOneBitCharacter(bits) {
    const n = bits.length;
    let i = 0;
    while (i < n - 1) {
        i += 1 + bits[i];
    }
    return i === n - 1;
}

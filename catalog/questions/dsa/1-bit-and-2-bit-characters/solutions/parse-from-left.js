function isOneBitCharacter(bits) {
    const last = bits.length - 1;
    let i = 0; // where the next character starts
    while (i < last) {
        const length = 1 + bits[i]; // a 0 stands alone, a 1 takes the next bit too
        i += length;
    }
    return i === last;
}

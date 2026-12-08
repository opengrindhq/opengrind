function isBinary(bits) {
    for (const c of bits) {
        if (c !== '0' && c !== '1') return false;
    }
    return true;
}

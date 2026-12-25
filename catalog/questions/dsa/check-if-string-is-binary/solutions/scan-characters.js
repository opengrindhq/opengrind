function isBinary(bits) {
    for (const ch of bits) {
        if (ch !== '0' && ch !== '1') return false;
    }
    return true;
}

function encodeNumber(num) {
    let v = num + 1;
    let bits = '';
    while (v > 1) {
        bits = (v % 2) + bits;
        v = Math.floor(v / 2);
    }
    return bits;
}

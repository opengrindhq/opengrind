function kthLuckyNumber(k) {
    let m = k + 1;
    let out = '';
    while (m > 1) {
        out = (m % 2 === 1 ? '7' : '4') + out;
        m = Math.floor(m / 2);
    }
    return out;
}

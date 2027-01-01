function copyBits(n) {
    let answer = n;
    for (let i = 9; i >= 0; i--) {
        const bit = (n >> i) & 1;  // bit i of n
        const target = i + 10;  // the place it is copied to
        if (bit === 1) {
            answer |= 1 << target;
        } else {
            answer &= ~(1 << target);
        }
    }
    return answer;
}

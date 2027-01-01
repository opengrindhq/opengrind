function countLuckyNumbers(l, r) {
    let count = 0;
    for (let x = l; x <= r; x++) {
        const root = Math.floor(Math.sqrt(x));
        const remainder = x % root;
        if (remainder === 0) count++;
    }
    return count;
}

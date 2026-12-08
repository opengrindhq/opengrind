function kthChildGender(n, k) {
    let x = k - 1;
    let ones = 0;
    while (x > 0) {
        ones += x % 2;
        x = Math.floor(x / 2);
    }
    return ones % 2 === 0;
}

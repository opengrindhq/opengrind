function minPalindromeGap(x) {
    const limit = 2 ** x.toString(2).length;  // the first number with one more bit than x
    for (let total = x + 1; total < limit; total++) {
        const y = total - x;
        const forwards = total.toString(2);
        const backwards = forwards.split('').reverse().join('');
        if (forwards === backwards) return y;
    }
    return -1;
}

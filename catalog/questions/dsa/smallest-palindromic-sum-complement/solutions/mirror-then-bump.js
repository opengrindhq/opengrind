function minPalindromeGap(x) {
    const bits = x.toString(2);
    const n = bits.length;
    const half = Math.floor((n + 1) / 2);
    const drop = n % 2;
    const build = (top) => parseInt(top + top.split('').reverse().join('').slice(drop), 2);
    const top = bits.slice(0, half);
    if (build(top) > x) return build(top) - x;
    const digits = top.split('');
    let i = half - 1;
    while (i >= 0 && digits[i] === '1') { digits[i] = '0'; i--; }
    if (i < 0) return -1;
    digits[i] = '1';
    return build(digits.join('')) - x;
}

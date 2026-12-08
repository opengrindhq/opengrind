function nextSmallerPalindrome(s) {
    const n = s.length;
    const half = s.slice(0, Math.ceil(n / 2)).split('');
    let i = half.length - 1;
    while (half[i] === '0') {
        half[i] = '9';
        i--;
    }
    half[i] = String(Number(half[i]) - 1);
    if (half[0] === '0') {
        return n === 1 ? '0' : '9'.repeat(n - 1);
    }
    const lowered = half.join('');
    return lowered + lowered.slice(0, Math.floor(n / 2)).split('').reverse().join('');
}

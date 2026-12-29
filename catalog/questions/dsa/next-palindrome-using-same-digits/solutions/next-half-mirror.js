function nextPalindrome(s) {
    const n = s.length;
    const m = Math.floor(n / 2);
    const middle = n % 2 === 1 ? s[m] : '';
    const left = s.slice(0, m).split('');
    const last = m - 1;
    let tail = last;
    let i = tail - 1;
    while (i >= 0 && left[i] >= left[tail]) {
        tail = i;
        i--;
    }
    if (i < 0) return '';
    let j = last;
    while (left[j] <= left[i]) j--;
    [left[i], left[j]] = [left[j], left[i]];
    for (let a = tail, b = last; a < b; a++, b--) {
        [left[a], left[b]] = [left[b], left[a]];
    }
    const half = left.join('');
    return half + middle + left.reverse().join('');
}

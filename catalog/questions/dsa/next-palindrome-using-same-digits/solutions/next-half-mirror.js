function nextPalindrome(s) {
    const n = s.length;
    const m = Math.floor(n / 2);
    const left = s.slice(0, m).split('');
    const mid = n % 2 === 1 ? s.slice(m, m + 1) : '';
    let i = left.length - 2;
    while (i >= 0 && left[i] >= left[i + 1]) i--;
    if (i < 0) return '';
    let j = left.length - 1;
    while (left[j] <= left[i]) j--;
    [left[i], left[j]] = [left[j], left[i]];
    let a = i + 1, b = left.length - 1;
    while (a < b) {
        [left[a], left[b]] = [left[b], left[a]];
        a++;
        b--;
    }
    const half = left.join('');
    return half + mid + half.split('').reverse().join('');
}

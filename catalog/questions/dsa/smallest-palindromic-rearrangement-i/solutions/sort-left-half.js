function smallestPalindrome(s) {
    const n = s.length;
    const left = s.slice(0, Math.floor(n / 2)).split('').sort().join('');
    const mid = n % 2 === 1 ? s[Math.floor(n / 2)] : '';
    return left + mid + left.split('').reverse().join('');
}

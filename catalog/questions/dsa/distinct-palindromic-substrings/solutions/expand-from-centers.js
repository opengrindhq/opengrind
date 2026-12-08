function palindromicSubstrings(s) {
    const found = new Set();
    const n = s.length;
    for (let center = 0; center < 2 * n - 1; center++) {
        let left = Math.floor(center / 2);
        let right = left + center % 2;
        while (left >= 0 && right < n && s[left] === s[right]) {
            found.add(s.slice(left, right + 1));
            left--;
            right++;
        }
    }
    return [...found].sort();
}

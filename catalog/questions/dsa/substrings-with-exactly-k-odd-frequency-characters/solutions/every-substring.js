function countOddSubstrings(s, k) {
    const n = s.length;
    let ans = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(5).fill(0); // how many times each letter appears in the substring
        let odd = 0; // how many of those counts are odd
        for (let end = start; end < n; end++) {
            const letter = s.charCodeAt(end) - 97;
            counts[letter]++;
            odd += counts[letter] % 2 === 1 ? 1 : -1;
            if (odd === k) ans++;
        }
    }
    return ans;
}

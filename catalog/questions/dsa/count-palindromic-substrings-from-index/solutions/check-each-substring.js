function countPalindromesFrom(s, start, minLen) {
    const first = start - 1;
    let count = 0;
    for (let last = first + minLen - 1; last < s.length; last++) {
        // Compare the two ends, then the next pair in, until a pair differs or the middle is reached.
        let low = first, high = last;
        while (low < high && s[low] === s[high]) {
            low++;
            high--;
        }
        if (low >= high) count++;
    }
    return count;
}

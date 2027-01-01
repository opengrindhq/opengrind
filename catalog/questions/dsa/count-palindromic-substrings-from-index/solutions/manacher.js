function countPalindromesFrom(s, start, minLen) {
    // A separator on each side of every letter, so odd and even lengths both have a middle.
    const text = ['#'];
    for (const letter of s) text.push(letter, '#');
    const m = text.length;

    // radius[i]: how many steps out from i the two sides still match.
    const radius = new Array(m).fill(0);
    // The palindrome found so far that ends furthest right.
    let left = 0, right = 0;
    for (let i = 0; i < m; i++) {
        let known = 0;
        if (i < right) {
            const mirror = left + right - i;
            known = Math.min(right - i, radius[mirror]);
        }
        let low = i - known - 1, high = i + known + 1;
        while (low >= 0 && high < m && text[low] === text[high]) {
            low--;
            high++;
        }
        radius[i] = high - i - 1;
        if (high - 1 > right) {
            left = low + 1;
            right = high - 1;
        }
    }

    const first = start - 1;
    let count = 0;
    for (let last = first + minLen - 1; last < s.length; last++) {
        const length = last - first + 1;
        const middle = first + last + 1;
        // The radius at a middle is also the length of the longest palindrome there.
        const reach = radius[middle];
        if (reach >= length) count++;
    }
    return count;
}

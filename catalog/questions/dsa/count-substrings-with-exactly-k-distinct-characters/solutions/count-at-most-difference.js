function atMost(s, k) {
    if (k <= 0) return 0;
    const counts = new Array(26).fill(0);
    let distinct = 0, left = 0, total = 0;
    for (let right = 0; right < s.length; right++) {
        if (counts[s.charCodeAt(right) - 97]++ === 0) distinct++;
        while (distinct > k) {
            if (--counts[s.charCodeAt(left) - 97] === 0) distinct--;
            left++;
        }
        total += right - left + 1;
    }
    return total;
}

function countKDistinct(s, k) {
    return atMost(s, k) - atMost(s, k - 1);
}

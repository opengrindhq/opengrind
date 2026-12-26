function atMost(s, limit) {
    if (limit <= 0) return 0;
    const counts = new Array(26).fill(0);
    let distinct = 0, left = 0, total = 0;
    for (let right = 0; right < s.length; right++) {
        if (counts[s.charCodeAt(right) - 97]++ === 0) distinct++;
        while (distinct > limit) {
            if (--counts[s.charCodeAt(left) - 97] === 0) distinct--;
            left++;
        }
        const width = right - left + 1;  // every start from left to right fits
        total += width;
    }
    return total;
}

function countKDistinct(s, k) {
    const atMostK = atMost(s, k);
    const fewer = atMost(s, k - 1);
    return atMostK - fewer;
}

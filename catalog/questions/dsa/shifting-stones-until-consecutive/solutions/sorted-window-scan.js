function stoneMoves(stones) {
    const s = [...stones].sort((a, b) => a - b);
    const n = s.length;
    const most = Math.max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2));
    let least = n;
    let j = 0;
    for (let i = 0; i < n; i++) {
        const end = s[i] + n - 1;
        while (j + 1 < n && s[j + 1] <= end) j++;
        const count = j - i + 1;
        const moves = count === n - 1 && s[j] - s[i] + 1 === n - 1 ? 2 : n - count;
        least = Math.min(least, moves);
    }
    return [least, most];
}

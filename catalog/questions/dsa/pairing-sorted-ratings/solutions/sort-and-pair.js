function pairRatings(ratings) {
    const n = ratings.length;
    if (n % 2 === 1) return [[-1]];
    const s = [...ratings].sort((a, b) => a - b);
    const out = [];
    for (let i = 0; i < n; i += 2) out.push([s[i], s[i + 1]]);
    return out;
}

// How many of the sorted days are at or before t.
function countAtMost(days, t) {
    let lo = 0, hi = days.length;  // days before lo count, days from hi on don't
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (days[mid] <= t) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}

// How many of the sorted days are before t.
function countBelow(days, t) {
    let lo = 0, hi = days.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (days[mid] < t) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}

function fullBloomFlowers(flowers, people) {
    const starts = flowers.map((flower) => flower[0]).sort((a, b) => a - b);
    const ends = flowers.map((flower) => flower[1]).sort((a, b) => a - b);
    const answer = [];
    for (const t of people) {
        const started = countAtMost(starts, t);
        const ended = countBelow(ends, t);  // a flower that ends on day t is still in bloom
        const inBloom = started - ended;
        answer.push(inBloom);
    }
    return answer;
}

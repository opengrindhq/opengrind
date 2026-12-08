function countEvenOddFrequencies(arr) {
    const counts = new Map();
    for (const v of arr) counts.set(v, (counts.get(v) || 0) + 1);
    let odd = 0;
    for (const c of counts.values()) {
        if (c % 2 === 1) odd++;
    }
    return [odd, counts.size - odd];
}

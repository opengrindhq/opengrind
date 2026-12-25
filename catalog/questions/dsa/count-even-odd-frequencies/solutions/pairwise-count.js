function countEvenOddFrequencies(arr) {
    let odd = 0;
    let even = 0;
    const seen = new Set();
    for (const value of arr) {
        if (seen.has(value)) continue; // counted already: each value counts once
        seen.add(value);
        let tally = 0;
        for (const x of arr) {
            if (x === value) tally++;
        }
        if (tally % 2 === 1) odd++;
        else even++;
    }
    return [odd, even];
}

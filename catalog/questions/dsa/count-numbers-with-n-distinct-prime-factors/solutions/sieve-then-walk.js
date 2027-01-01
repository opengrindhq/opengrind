function countWithPrimeFactors(lows, highs, counts) {
    let limit = 0;
    for (const high of highs) limit = Math.max(limit, high);
    const distinct = new Array(limit + 1).fill(0);
    for (let p = 2; p <= limit; p++) {
        const hits = distinct[p]; // how many smaller primes divide p
        if (hits === 0) {
            for (let m = p; m <= limit; m += p) distinct[m]++;
        }
    }
    const answer = [];
    for (let i = 0; i < lows.length; i++) {
        let matches = 0;
        for (let x = lows[i]; x <= highs[i]; x++) {
            if (distinct[x] === counts[i]) matches++;
        }
        answer.push(matches);
    }
    return answer;
}

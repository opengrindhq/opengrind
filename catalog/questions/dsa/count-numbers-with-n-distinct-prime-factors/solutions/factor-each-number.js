function distinctPrimes(x) {
    let count = 0;
    let rest = x;
    for (let d = 2; d * d <= rest; d++) {
        if (rest % d === 0) {
            count++;
            while (rest % d === 0) rest /= d;
        }
    }
    // Nothing up to the square root of what is left divides it, so it is 1 or one last prime.
    if (rest > 1) count++;
    return count;
}

function countWithPrimeFactors(lows, highs, counts) {
    const answer = [];
    for (let i = 0; i < lows.length; i++) {
        let matches = 0;
        for (let x = lows[i]; x <= highs[i]; x++) {
            if (distinctPrimes(x) === counts[i]) matches++;
        }
        answer.push(matches);
    }
    return answer;
}

function isPrime(x) {
    if (x < 2) return false;
    for (let d = 2; d * d <= x; d++) {
        if (x % d === 0) return false;
    }
    return true;
}

function smallestAdditionToPrime(values) {
    let total = 0;
    for (const v of values) total += v;
    let gap = 0;
    while (!isPrime(total + gap)) gap++;
    return gap;
}

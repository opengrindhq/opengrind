function smallestPrefixWithKPrimes(queries) {
    const answers = [];
    for (const [a, b, k] of queries) {
        let answer = -1;
        let found = 0;
        for (let x = a; x <= b; x++) {
            const divisor = smallestDivisor(x); // x itself when nothing smaller divides it
            if (x > 1 && divisor === x) found++;
            if (found === k) {
                answer = x;
                break;
            }
        }
        answers.push(answer);
    }
    return answers;
}

function smallestDivisor(x) {
    for (let d = 2; d * d <= x; d++)
        if (x % d === 0) return d;
    return x;
}

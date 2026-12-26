function digitSumInverse(n) {
    // An answer x sits below n by exactly its digit sum. It has no more digits than n,
    // and a digit is at most 9, so the gap is at most 9 for each digit of n.
    const digits = String(n).length;
    const maxGap = 9 * digits;
    const low = Math.max(1, n - maxGap);
    const answers = [];
    for (let x = low; x < n; x++) {
        let digitSum = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) digitSum += y % 10;
        const total = x + digitSum;
        if (total === n) answers.push(x);
    }
    return answers.length ? answers : [-1];
}

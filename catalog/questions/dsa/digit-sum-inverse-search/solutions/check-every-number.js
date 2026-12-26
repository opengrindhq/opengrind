function digitSumInverse(n) {
    const answers = [];
    for (let x = 1; x < n; x++) {
        let digitSum = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) digitSum += y % 10;
        const total = x + digitSum;
        if (total === n) answers.push(x);
    }
    return answers.length ? answers : [-1];
}

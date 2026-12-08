function digitSumInverse(n) {
    // An answer x is at least n minus 9 times the number of digits of n.
    const low = Math.max(1, n - 9 * String(n).length);
    const answers = [];
    for (let x = low; x < n; x++) {
        let sum = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) sum += y % 10;
        if (x + sum === n) answers.push(x);
    }
    return answers.length ? answers : [-1];
}

function integerReplacement(n) {
    let m = n;
    let steps = 0;
    while (m > 1) {
        if (m % 2 === 0) {
            m /= 2;
        } else if (m === 3 || m % 4 === 1) {
            m -= 1;
        } else {
            m += 1;
        }
        steps++;
    }
    return steps;
}

function integerReplacement(n) {
    let m = n;
    let steps = 0;
    while (m > 1) {
        if (m % 2 === 0) {
            m /= 2;
        } else {
            // A halving always follows. Going down lands on low, going up on high.
            const low = (m - 1) / 2;
            const high = low + 1;
            if (m === 3 || high % 2 === 1) {
                m -= 1;
            } else {
                m += 1;
            }
        }
        steps++;
    }
    return steps;
}

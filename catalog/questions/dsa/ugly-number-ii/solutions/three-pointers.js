function nthUglyNumber(n) {
    const ugly = new Array(n).fill(1);
    // Each pointer is the index of the earliest ugly number whose multiple by that factor is still to come.
    let i2 = 0, i3 = 0, i5 = 0;
    for (let k = 1; k < n; k++) {
        const by2 = 2 * ugly[i2], by3 = 3 * ugly[i3], by5 = 5 * ugly[i5];
        ugly[k] = Math.min(by2, by3, by5);
        // Move every pointer that produced the chosen number, so a tie is not listed twice.
        if (ugly[k] === by2) i2++;
        if (ugly[k] === by3) i3++;
        if (ugly[k] === by5) i5++;
    }
    return ugly[n - 1];
}

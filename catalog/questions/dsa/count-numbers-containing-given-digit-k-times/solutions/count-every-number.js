function countDigitTimes(low, high, digit, times) {
    let count = 0;
    for (let n = low; n <= high; n++) {
        // Read n's digits from the last one, and count the copies of digit.
        let copies = 0;
        let rest = n;
        while (rest > 0) {
            if (rest % 10 === digit) copies++;
            rest = Math.floor(rest / 10);
        }
        if (copies === times) count++;
    }
    return count;
}

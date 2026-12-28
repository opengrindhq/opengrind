function smallestBinaryMultiple(n) {
    let count = 0;
    while (true) {
        count++;
        const number = count.toString(2);
        // Divide digit by digit: the number can be too long for an exact Number.
        let rest = 0;
        for (const digit of number) {
            rest = (10 * rest + Number(digit)) % n;
        }
        if (rest === 0) {
            return number;
        }
    }
}

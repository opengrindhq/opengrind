function countExactlyTwoZeroBits(low, high) {
    let count = 0;
    for (let length = 3; length <= 30; length++) {
        const full = 2 ** length - 1;
        for (let i = 0; i < length - 1; i++) {
            for (let j = i + 1; j < length - 1; j++) {
                const value = full - 2 ** i - 2 ** j;
                if (value >= low && value <= high) {
                    count++;
                }
            }
        }
    }
    return count;
}

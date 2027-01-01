function countExactlyTwoZeroBits(low, high) {
    let count = 0;
    const longest = high.toString(2).length;
    for (let length = 3; length <= longest; length++) {
        const full = 2 ** length - 1;
        for (let i = 0; i < length - 1; i++) {
            for (let j = i + 1; j < length - 1; j++) {
                const first = 2 ** i;
                const second = 2 ** j;
                const value = full - first - second;
                if (value >= low && value <= high) {
                    count++;
                }
            }
        }
    }
    return count;
}

function countExactlyTwoZeroBits(low, high) {
    let count = 0;
    for (let x = low; x <= high; x++) {
        const binary = x.toString(2);
        let zeros = 0;
        for (const digit of binary) {
            if (digit === "0") {
                zeros++;
            }
        }
        if (zeros === 2) {
            count++;
        }
    }
    return count;
}

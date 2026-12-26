function countSetBits(n) {
    let count = 0;
    while (n > 0) {
        count += n & 1;
        n >>>= 1;
    }
    return count;
}

function minimizeXor(num1, num2) {
    const target = countSetBits(num2);
    let x = num1;
    let current = countSetBits(x);

    while (current > target) {
        // Clear the lowest set bit
        x &= x - 1;
        current--;
    }

    while (current < target) {
        // Set the lowest position where x has a 0
        for (let i = 0; i < 32; i++) {
            if ((x & (1 << i)) === 0) {
                x |= (1 << i);
                current++;
                break;
            }
        }
    }

    return x >>> 0;
}

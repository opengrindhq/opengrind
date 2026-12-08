function findKthBit(n, k) {
    let flipped = false;
    while (n > 1) {
        const middle = 2 ** (n - 1);
        if (k === middle) {
            return flipped ? '0' : '1';
        }
        if (k > middle) {
            // The right half is the left half read backwards, with every bit changed.
            k = 2 ** n - k;
            flipped = !flipped;
        }
        n--;
    }
    return flipped ? '1' : '0';
}

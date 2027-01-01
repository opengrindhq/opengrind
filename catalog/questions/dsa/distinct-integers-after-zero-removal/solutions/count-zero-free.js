function distinctAfterZeroRemoval(n) {
    const digits = String(n);
    const places = digits.length;
    // Numbers shorter than n are all below it, so each place can hold any of 1 to 9.
    let shorter = 0;
    for (let length = 1; length < places; length++) shorter += 9 ** length;
    let total = shorter;
    for (let i = 0; i < places; i++) {
        // Every place before this one matches n.
        const digit = Number(digits[i]);
        // No zero-free number can match n here, and any digit from 1 up is too big.
        if (digit === 0) return total;
        const smaller = digit - 1;
        const free = 9 ** (places - i - 1);
        const added = smaller * free;
        total += added;
    }
    // n has no zero, so n itself counts.
    total += 1;
    return total;
}

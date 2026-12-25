function decrypt(code, k) {
    const n = code.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        let total = 0;
        if (k > 0) {
            for (let j = 1; j <= k; j++) total += code[(i + j) % n];
        } else {
            // Add n first, so the position never goes below zero.
            for (let j = 1; j <= -k; j++) total += code[(i - j + n) % n];
        }
        result.push(total);
    }
    return result;
}

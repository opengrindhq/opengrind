function findMinimumOperations(s1, s2, s3) {
    const total = s1.length + s2.length + s3.length;
    const limit = Math.min(s1.length, s2.length, s3.length);
    let shared = 0;
    while (shared < limit) {
        const letter1 = s1[shared], letter2 = s2[shared], letter3 = s3[shared];
        if (letter1 !== letter2 || letter2 !== letter3) break;
        shared++;
    }
    if (shared === 0) return -1;
    return total - 3 * shared;
}

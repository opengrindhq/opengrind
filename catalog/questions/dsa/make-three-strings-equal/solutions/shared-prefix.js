function findMinimumOperations(s1, s2, s3) {
    let shared = 0;
    const limit = Math.min(s1.length, s2.length, s3.length);
    while (shared < limit && s1[shared] === s2[shared] && s2[shared] === s3[shared]) {
        shared++;
    }
    if (shared === 0) return -1;
    return s1.length + s2.length + s3.length - 3 * shared;
}

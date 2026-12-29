function countFairIndexes(a, b) {
    const n = a.length;
    let count = 0;
    // k stops at n - 2, so the right parts are never empty.
    for (let k = 0; k < n - 1; k++) {
        let leftA = 0, leftB = 0;
        for (let i = 0; i <= k; i++) {
            leftA += a[i];
            leftB += b[i];
        }
        let rightA = 0, rightB = 0;
        for (let i = k + 1; i < n; i++) {
            rightA += a[i];
            rightB += b[i];
        }
        if (leftA === rightA && leftA === leftB && leftA === rightB) count++;
    }
    return count;
}

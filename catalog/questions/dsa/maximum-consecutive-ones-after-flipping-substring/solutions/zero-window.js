function maxConsecutiveOnes(s, k) {
    const n = s.length;
    // Zero positions, with -1 and n standing in for the two edges of the string.
    const zeros = [-1];
    for (let i = 0; i < n; i++) {
        if (s[i] === '0') zeros.push(i);
    }
    zeros.push(n);
    if (zeros.length === 2) return n;
    let best = 0, left = 1;
    for (let right = 1; right < zeros.length - 1; right++) {
        let first = zeros[left];
        const last = zeros[right];
        // One stretch must reach from the first zero of the group to the last.
        while (last - first + 1 > k) {
            left++;
            first = zeros[left];
        }
        const before = zeros[left - 1];
        const after = zeros[right + 1];
        const length = after - before - 1; // the boxes strictly between the two zeros left alone
        best = Math.max(best, length);
    }
    return best;
}

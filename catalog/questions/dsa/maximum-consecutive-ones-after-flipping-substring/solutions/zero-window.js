function maxConsecutiveOnes(s, k) {
    const n = s.length;
    const zeros = [-1];
    for (let i = 0; i < n; i++) {
        if (s[i] === '0') zeros.push(i);
    }
    zeros.push(n);
    if (zeros.length === 2) return n;
    let best = 0, left = 1;
    for (let right = 1; right < zeros.length - 1; right++) {
        while (zeros[right] - zeros[left] + 1 > k) left++;
        best = Math.max(best, zeros[right + 1] - zeros[left - 1] - 1);
    }
    return best;
}

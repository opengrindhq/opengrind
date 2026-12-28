function smallestStable(digits, k) {
    const n = digits.length;
    const prefix = digits.slice(0, k).split('');
    let repeated = '';
    for (let i = 0; i < n; i++) repeated += prefix[i % k];
    // The first position where the two strings differ decides which is larger.
    let at = 0;
    while (at < n && repeated[at] === digits[at]) at++;
    const smaller = at < n && repeated[at] < digits[at];
    if (!smaller) return repeated;
    // Add one to the prefix: each 9 at its end turns into 0 and carries to the left.
    let j = k - 1;
    while (prefix[j] === '9') {
        prefix[j] = '0';
        j--;
    }
    prefix[j] = String(Number(prefix[j]) + 1);
    repeated = '';
    for (let i = 0; i < n; i++) repeated += prefix[i % k];
    return repeated;
}

function minOperations(s) {
    const first = s.indexOf('1');
    if (first < 0) return 0;
    let ones = 0;
    for (const c of s) {
        if (c === '1') ones++;
    }
    return ones + s.length - first - 1;
}

function smallestStable(digits, k) {
    const n = digits.length;
    const prefix = digits.slice(0, k).split('');
    const build = () => {
        let out = '';
        for (let i = 0; i < n; i++) out += prefix[i % k];
        return out;
    };
    const repeated = build();
    if (repeated >= digits) return repeated;
    let j = k - 1;
    while (prefix[j] === '9') { prefix[j] = '0'; j--; }
    prefix[j] = String(Number(prefix[j]) + 1);
    return build();
}

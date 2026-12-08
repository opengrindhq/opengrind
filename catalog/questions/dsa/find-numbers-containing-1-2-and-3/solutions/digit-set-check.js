function findNumbers(nums) {
    const found = new Set();
    for (const n of nums) {
        const s = String(n);
        if (s.includes('1') && s.includes('2') && s.includes('3')) {
            found.add(n);
        }
    }
    return [...found].sort((a, b) => a - b);
}

function findNumbers(nums) {
    const found = new Set();
    for (const n of nums) {
        const digits = String(n);
        const missing = [...'123'].filter((d) => !digits.includes(d));
        if (missing.length === 0) {
            found.add(n);
        }
    }
    const answer = [...found].sort((a, b) => a - b);
    return answer;
}

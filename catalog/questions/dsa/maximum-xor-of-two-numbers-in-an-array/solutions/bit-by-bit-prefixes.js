function findMaximumXor(nums) {
    let answer = 0;
    for (let bit = 30; bit >= 0; bit--) {
        answer = answer * 2;
        const candidate = answer + 1;
        const prefixes = new Set();
        for (const x of nums) prefixes.add(x >> bit);
        for (const p of prefixes) {
            if (prefixes.has(p ^ candidate)) {
                answer = candidate;
                break;
            }
        }
    }
    return answer;
}

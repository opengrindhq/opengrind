function findNumbers(nums) {
    const kept = [];
    for (const n of nums) {
        const digits = String(n);
        const missing = [...'123'].filter((d) => !digits.includes(d));
        if (missing.length === 0) {
            let at = 0;
            while (at < kept.length && kept[at] !== n) at++;
            if (at === kept.length) kept.push(n);
        }
    }
    const answer = [...kept].sort((a, b) => a - b);
    return answer;
}

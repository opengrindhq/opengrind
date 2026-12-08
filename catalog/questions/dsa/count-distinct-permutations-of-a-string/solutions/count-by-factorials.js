function countDistinctPermutations(s) {
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    let result = 1;
    for (let i = 2; i <= s.length; i++) result *= i;
    for (const k of counts.values()) {
        for (let i = 2; i <= k; i++) result /= i;
    }
    return result;
}

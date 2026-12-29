function countDistinctPermutations(s) {
    const counts = new Map();
    for (const c of s) counts.set(c, (counts.get(c) || 0) + 1);
    let result = 1;
    for (let i = 2; i <= s.length; i++) result *= i;
    for (const k of counts.values()) {
        let repeats = 1;  // the ways the k copies of this letter can trade places
        for (let i = 2; i <= k; i++) repeats *= i;
        result /= repeats;
    }
    return result;
}

function countOptions(pants, shirts, shoes, skirts, budget) {
    const pairSums = (a, b) => {
        const sums = [];
        for (const x of a) for (const y of b) sums.push(x + y);
        return sums.sort((p, q) => p - q);
    };
    const left = pairSums(pants, shirts);
    const right = pairSums(shoes, skirts);
    let ways = 0;
    let j = right.length - 1;
    for (const first of left) {
        const room = budget - first;
        // Later left sums leave no more room, so a right sum dropped here never fits again.
        while (j >= 0 && right[j] > room) j--;
        if (j < 0) break;
        // right[j] fits, and so does every sum before it.
        const fits = j + 1;
        ways += fits;
    }
    return ways;
}

function countOptions(pants, shirts, shoes, skirts, budget) {
    const pairSums = (a, b) => {
        const sums = [];
        for (const x of a) for (const y of b) sums.push(x + y);
        return sums.sort((p, q) => p - q);
    };
    const left = pairSums(pants, shirts);
    const right = pairSums(shoes, skirts);
    let total = 0;
    let j = right.length - 1;
    for (const l of left) {
        while (j >= 0 && l + right[j] > budget) j--;
        if (j < 0) break;
        total += j + 1;
    }
    return total;
}

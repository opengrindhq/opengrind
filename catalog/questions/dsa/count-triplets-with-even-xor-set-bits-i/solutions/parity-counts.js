function countEvenXorTriplets(a, b, c) {
    const parityCounts = (values) => {
        const counts = [0, 0];
        for (const v of values) {
            const ones = v.toString(2).split('').filter((ch) => ch === '1').length;
            counts[ones % 2]++;
        }
        return counts;
    };
    const pa = parityCounts(a);
    const pb = parityCounts(b);
    const pc = parityCounts(c);
    let total = 0;
    for (let x = 0; x < 2; x++)
        for (let y = 0; y < 2; y++)
            for (let z = 0; z < 2; z++) {
                const odds = x + y + z;
                const group = pa[x] * pb[y] * pc[z];
                if (odds % 2 === 0) total += group;
            }
    return total;
}

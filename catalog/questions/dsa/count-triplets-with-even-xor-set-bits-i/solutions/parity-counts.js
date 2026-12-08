function countEvenXorTriplets(a, b, c) {
    const parityCounts = (values) => {
        const counts = [0, 0];
        for (const v of values) {
            const ones = v.toString(2).split('').filter((ch) => ch === '1').length;
            counts[ones % 2]++;
        }
        return counts;
    };
    const pa = parityCounts(a), pb = parityCounts(b), pc = parityCounts(c);
    let total = 0;
    for (let x = 0; x < 2; x++)
        for (let y = 0; y < 2; y++)
            for (let z = 0; z < 2; z++)
                if ((x + y + z) % 2 === 0) total += pa[x] * pb[y] * pc[z];
    return total;
}

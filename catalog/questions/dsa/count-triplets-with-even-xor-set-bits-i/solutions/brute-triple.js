function countEvenXorTriplets(a, b, c) {
    const countOnes = (value) => value.toString(2).split('').filter((ch) => ch === '1').length;
    let total = 0;
    for (const x of a)
        for (const y of b)
            for (const z of c) {
                const xor = x ^ y ^ z;
                const ones = countOnes(xor);
                if (ones % 2 === 0) total++;
            }
    return total;
}

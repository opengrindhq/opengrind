function countUniqueXorTriplets(nums) {
    const values = [...new Set(nums)];
    const pairs = new Array(2048).fill(false);  // values up to 1500 fit in 11 bits, so every XOR is below 2048
    for (const a of values)
        for (const b of values)
            pairs[a ^ b] = true;
    const results = new Array(2048).fill(false);
    for (let p = 0; p < 2048; p++)
        if (pairs[p])
            for (const c of values)
                results[p ^ c] = true;
    return results.filter(Boolean).length;
}

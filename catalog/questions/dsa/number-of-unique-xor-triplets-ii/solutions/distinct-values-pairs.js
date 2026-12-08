function countUniqueXorTriplets(nums) {
    const distinct = [...new Set(nums)];
    const pairs = new Array(2048).fill(false);
    for (const a of distinct)
        for (const b of distinct)
            pairs[a ^ b] = true;
    const results = new Array(2048).fill(false);
    for (let p = 0; p < 2048; p++)
        if (pairs[p])
            for (const c of distinct)
                results[p ^ c] = true;
    return results.filter(Boolean).length;
}

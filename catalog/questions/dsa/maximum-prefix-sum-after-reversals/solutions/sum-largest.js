function maxPrefixSum(a, k) {
    const b = [...a].sort((x, y) => y - x);
    let total = 0;
    for (let i = 0; i < k; i++) total += b[i];
    return total;
}

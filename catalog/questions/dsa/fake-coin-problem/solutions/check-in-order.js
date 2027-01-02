function findFakeCoin(prefixSums) {
    for (let i = 0; i < prefixSums.length; i++) {
        const total = prefixSums[i];
        if (total === i) return i;
    }
    return -1;
}

function sampleIndices(low, high) {
    const k = low + Math.floor(Math.random() * (high - low + 1));
    const taken = new Array(12).fill(false);
    const picked = [];
    while (picked.length < k) {
        const index = Math.floor(Math.random() * 12);
        if (!taken[index]) {
            taken[index] = true;
            picked.push(index);
        }
    }
    return picked;
}

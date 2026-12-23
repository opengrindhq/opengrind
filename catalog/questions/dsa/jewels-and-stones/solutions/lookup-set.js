function numJewelsInStones(jewels, stones) {
    let count = 0;
    const jewelTypes = new Set();
    for (const jewel of jewels) {
        jewelTypes.add(jewel);
    }
    for (let i = 0; i < stones.length; i++) {
        const stone = stones[i];
        if (jewelTypes.has(stone)) {
            count++;
        }
    }
    return count;
}

function numJewelsInStones(jewels, stones) {
    const jewelTypes = new Set(jewels);
    let count = 0;
    for (const stone of stones) {
        if (jewelTypes.has(stone)) count++;
    }
    return count;
}

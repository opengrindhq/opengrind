function numJewelsInStones(jewels, stones) {
    let count = 0;
    for (let i = 0; i < stones.length; i++) {
        const stone = stones[i];
        for (let j = 0; j < jewels.length; j++) {
            const jewel = jewels[j];
            if (jewel === stone) {
                count++;
                break;  // a stone counts once, so stop at its match
            }
        }
    }
    return count;
}

function maxCoins(heroes, monsters, coins) {
    // Sort positions, so each monster keeps its own coins.
    const order = [...monsters.keys()].sort((a, b) => monsters[a] - monsters[b]);
    const powers = order.map(i => monsters[i]);
    const rewards = order.map(i => coins[i]);
    const totals = [0]; // totals[k] is the coins of the k weakest monsters
    for (const reward of rewards) totals.push(totals[totals.length - 1] + reward);

    const answer = [];
    for (const hero of heroes) {
        // The hero beats the first lo monsters, and none from index hi on.
        let lo = 0, hi = powers.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (powers[mid] <= hero) lo = mid + 1;
            else hi = mid;
        }
        answer.push(totals[lo]);
    }
    return answer;
}

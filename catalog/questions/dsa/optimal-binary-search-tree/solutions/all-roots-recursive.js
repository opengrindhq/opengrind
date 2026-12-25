function minSearchCost(keys, freq) {
    function bestCost(i, j) {
        // Cheapest tree for the keys at positions i through j.
        let weight = 0;
        for (let k = i; k <= j; k++) weight += freq[k];
        let cheapest = Infinity;
        for (let r = i; r <= j; r++) {
            // The key at r goes on top. A side with no keys costs 0.
            const left = r > i ? bestCost(i, r - 1) : 0;
            const right = r < j ? bestCost(r + 1, j) : 0;
            // Every count of the run is paid once here; the sides pay for the deeper levels.
            const total = weight + left + right;
            cheapest = Math.min(cheapest, total);
        }
        const cost = cheapest;
        return cost;
    }

    const answer = bestCost(0, keys.length - 1);
    return answer;
}

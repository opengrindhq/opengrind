function minCost(nums) {
    // The least total that empties `rest`, found by trying every element a round can leave.
    function cheapest(rest) {
        if (rest.length < 3) {
            return Math.max(...rest);
        }
        let best = -1;
        for (let i = 0; i < 3; i++) {
            const kept = rest[i];
            const one = rest[i === 0 ? 1 : 0];
            const two = rest[i === 2 ? 1 : 2];
            const pay = Math.max(one, two);
            const left = [kept, ...rest.slice(3)];
            const after = cheapest(left);
            const total = pay + after;
            if (best === -1 || total < best) {
                best = total;
            }
        }
        return best;
    }
    return cheapest(nums);
}

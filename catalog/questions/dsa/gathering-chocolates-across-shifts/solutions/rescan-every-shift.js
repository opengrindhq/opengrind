function minCost(nums, x) {
    const n = nums.length;
    let answer = Infinity;
    for (let k = 0; k < n; k++) {
        const cheapest = [];
        let buying = 0;
        for (let kind = 0; kind < n; kind++) {
            // Every price this kind has had during shifts 0 to k.
            let price = nums[kind];
            for (let t = 1; t <= k; t++) {
                price = Math.min(price, nums[(kind - t + n) % n]);
            }
            cheapest.push(price);
            buying += price;
        }
        const shifting = k * x;
        const total = buying + shifting;
        answer = Math.min(answer, total);
    }
    return answer;
}

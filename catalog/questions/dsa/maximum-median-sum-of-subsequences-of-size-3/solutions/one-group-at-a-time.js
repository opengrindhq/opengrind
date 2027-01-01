function maxMedianSum(nums) {
    const waiting = [...nums];
    let total = 0;
    const groups = Math.floor(nums.length / 3);
    for (let g = 0; g < groups; g++) {
        const large = waiting.reduce((a, b) => Math.max(a, b)); // can never be a median, so it is spent as the partner
        waiting.splice(waiting.indexOf(large), 1);
        const median = waiting.reduce((a, b) => Math.max(a, b)); // the best median still possible
        waiting.splice(waiting.indexOf(median), 1);
        const small = waiting.reduce((a, b) => Math.min(a, b)); // the cheapest number to lose
        waiting.splice(waiting.indexOf(small), 1);
        total += median;
    }
    return total;
}

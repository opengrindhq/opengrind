function minOperations(nums, target) {
    let total = 0;
    for (const v of nums) total += v;
    if (total < target) return -1;
    // count[k] is how many copies of 2 to the power k are available, including carried pairs.
    const count = new Array(65).fill(0);
    for (const v of nums) count[31 - Math.clz32(v)]++;
    let ops = 0;
    for (let bit = 0; 2 ** bit <= target; bit++) {
        const needed = Math.floor(target / 2 ** bit) % 2 === 1;
        if (needed) {
            if (count[bit] === 0) {
                // Split the nearest bigger power that has a copy, one level at a time.
                let higher = bit + 1;
                while (higher < 64 && count[higher] === 0) higher++;
                if (higher === 64) return -1;
                const splits = higher - bit;
                ops += splits;
                count[higher]--;
                for (let k = bit + 1; k < higher; k++) count[k]++;
                count[bit] += 2;
            }
            count[bit]--;
        }
        // Leftover copies of this power pair up into the next one at no cost.
        const pairs = Math.floor(count[bit] / 2);
        count[bit] -= 2 * pairs;
        count[bit + 1] += pairs;
    }
    return ops;
}

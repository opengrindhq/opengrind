function minOperations(nums, target) {
    let total = 0;
    for (const v of nums) total += v;
    if (total < target) return -1;
    const count = new Array(65).fill(0);
    for (const v of nums) {
        let power = 0;
        for (let x = v; x > 1; x /= 2) power++;
        count[power]++;
    }
    let ops = 0;
    for (let bit = 0; bit < 63; bit++) {
        if (Math.floor(target / 2 ** bit) % 2 === 1) {
            if (count[bit] === 0) {
                let higher = bit + 1;
                while (higher < 64 && count[higher] === 0) higher++;
                if (higher === 64) return -1;
                ops += higher - bit;
                count[higher]--;
                for (let k = bit + 1; k < higher; k++) count[k]++;
                count[bit] += 2;
            }
            count[bit]--;
        }
        count[bit + 1] += Math.floor(count[bit] / 2);
    }
    return ops;
}

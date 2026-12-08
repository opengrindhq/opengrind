/**
 * @param {number[]} nums
 * @param {number[]} cost
 * @param {number} k
 * @return {number}
 */
function minimumCost(nums, cost, k) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    const total = new Array(n + 1).fill(0);
    for (let j = 0; j < n; j++) {
        prefix[j + 1] = prefix[j] + nums[j];
        total[j + 1] = total[j] + cost[j];
    }
    // best[b]: the cheapest split of the first b numbers into exactly `pieces` pieces, -1 when impossible.
    let best = new Array(n + 1).fill(-1);
    best[0] = 0;
    let answer = -1;
    for (let pieces = 1; pieces <= n; pieces++) {
        // Each earlier cut a is a line with slope -total[a] and height best[a], read at x = prefix[b] + k * pieces.
        const slope = [];
        const height = [];
        let head = 0;
        const fresh = new Array(n + 1).fill(-1);
        for (let b = pieces; b <= n; b++) {
            const a = b - 1;
            if (best[a] >= 0) {
                const m = -total[a];
                const q = best[a];
                while (slope.length - head >= 2) {
                    const s = slope.length;
                    const m1 = slope[s - 2];
                    const q1 = height[s - 2];
                    const m2 = slope[s - 1];
                    const q2 = height[s - 1];
                    // BigInt keeps this product exact, since it can pass 2^53.
                    if (BigInt(q - q2) * BigInt(m1 - m2) <= BigInt(q2 - q1) * BigInt(m2 - m)) {
                        slope.pop();
                        height.pop();
                    } else {
                        break;
                    }
                }
                slope.push(m);
                height.push(q);
            }
            const x = prefix[b] + k * pieces;
            while (slope.length - head >= 2 && slope[head] * x + height[head] >= slope[head + 1] * x + height[head + 1]) {
                head++;
            }
            fresh[b] = slope[head] * x + height[head] + x * total[b];
        }
        best = fresh;
        if (best[n] >= 0 && (answer < 0 || best[n] < answer)) answer = best[n];
    }
    return answer;
}

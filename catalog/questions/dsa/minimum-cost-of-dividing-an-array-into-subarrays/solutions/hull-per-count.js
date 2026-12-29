/**
 * @param {number[]} nums
 * @param {number[]} cost
 * @param {number} k
 * @return {number}
 */
function minimumCost(nums, cost, k) {
    const n = nums.length;
    // prefix[b]: the sum of the first b numbers. total[b]: the sum of the first b costs.
    const prefix = new Array(n + 1).fill(0);
    const total = new Array(n + 1).fill(0);
    for (let j = 0; j < n; j++) {
        prefix[j + 1] = prefix[j] + nums[j];
        total[j + 1] = total[j] + cost[j];
    }
    // best[b]: the cheapest way to cut the first b numbers into exactly `pieces` pieces, Infinity when there is none.
    let best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    let answer = Infinity;
    for (let pieces = 1; pieces <= n; pieces++) {
        const before = best;
        best = new Array(n + 1).fill(Infinity);
        // kept from head on holds the cuts that can still win, earliest first. Seen as a line over the rate, cut a
        // starts at before[a] and climbs by the cost after it, so a later cut climbs more slowly.
        const kept = [];
        let head = 0;
        for (let b = pieces; b <= n; b++) {
            const a = b - 1;
            if (before[a] < Infinity) {
                while (kept.length - head >= 2) {
                    const first = kept[kept.length - 2];
                    const middle = kept[kept.length - 1];
                    const extraMiddle = before[middle] - before[first];
                    const savedMiddle = total[middle] - total[first];
                    const extraNew = before[a] - before[middle];
                    const savedNew = total[a] - total[middle];
                    // Middle beats first from rate extraMiddle / savedMiddle, and a beats middle from
                    // extraNew / savedNew. Multiplied out, so nothing is rounded. BigInt keeps the products
                    // exact, since they can pass 2^53.
                    if (BigInt(extraNew) * BigInt(savedMiddle) > BigInt(extraMiddle) * BigInt(savedNew)) break;
                    kept.pop();
                }
                kept.push(a);
            }
            // The rate only rises with b, so a cut that falls behind never leads again.
            const rate = prefix[b] + k * pieces;
            while (kept.length - head >= 2) {
                const first = kept[head];
                const second = kept[head + 1];
                const firstTotal = before[first] + rate * (total[b] - total[first]);
                const secondTotal = before[second] + rate * (total[b] - total[second]);
                if (secondTotal > firstTotal) break;
                head++;
            }
            const cut = kept[head];
            const covered = total[b] - total[cut];
            const price = before[cut] + rate * covered;
            best[b] = price;
        }
        answer = Math.min(answer, best[n]);
    }
    return answer;
}

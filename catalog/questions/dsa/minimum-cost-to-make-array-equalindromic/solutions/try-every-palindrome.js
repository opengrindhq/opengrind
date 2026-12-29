/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumCost(nums) {
    let best = null;
    for (let length = 1; length < 10; length++) {
        const start = 10 ** (Math.ceil(length / 2) - 1);
        // The front half fixes the whole palindrome, so walk the front halves.
        for (let half = start; half < start * 10; half++) {
            const front = String(half);
            const back = (length % 2 === 1 ? front.slice(0, -1) : front).split("").reverse().join("");
            const y = Number(front + back);
            let cost = 0;
            for (const x of nums) cost += Math.abs(x - y);
            if (best === null || cost < best) best = cost;
        }
    }
    return best;
}

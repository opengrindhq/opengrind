/**
 * @param {number[]} positions
 * @param {number[]} fees
 * @param {number} k
 * @return {number}
 */
function minPartitionCost(positions, fees, k) {
    const n = positions.length;
    let prev = new Array(n + 1).fill(Infinity); // prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0;
    let best = Infinity;
    // A last group from s to a position x costs slopes[s] * x + icepts[s], plus x * x.
    const slopes = positions.map((p) => -2 * p);
    const icepts = new Array(n).fill(0);

    // Line b is never the lowest when line c passes under line a no later than b does.
    const useless = (a, b, c) =>
        (icepts[c] - icepts[a]) * (slopes[a] - slopes[b]) <= (icepts[b] - icepts[a]) * (slopes[a] - slopes[c]);

    for (let g = 0; g < Math.min(k, n); g++) {
        const cur = new Array(n + 1).fill(Infinity);
        const starts = []; // starts still worth keeping, in the order they take the lead
        let head = 0; // starts before head have been passed for good
        for (let i = 1; i <= n; i++) {
            const s = i - 1;
            if (prev[s] < Infinity) {
                icepts[s] = prev[s] + fees[s] + positions[s] * positions[s];
                let keep = true;
                if (starts.length > head && slopes[starts[starts.length - 1]] === slopes[s]) {
                    // Equal positions give parallel lines: only the lower one matters.
                    if (icepts[starts[starts.length - 1]] <= icepts[s]) keep = false;
                    else starts.pop();
                }
                if (keep) {
                    while (starts.length - head >= 2 &&
                           useless(starts[starts.length - 2], starts[starts.length - 1], s)) {
                        starts.pop();
                    }
                    starts.push(s);
                }
            }
            if (starts.length > head) {
                const x = positions[i - 1];
                while (starts.length - head >= 2 &&
                       slopes[starts[head + 1]] * x + icepts[starts[head + 1]] <=
                           slopes[starts[head]] * x + icepts[starts[head]]) {
                    head++;
                }
                const start = starts[head];
                cur[i] = slopes[start] * x + icepts[start] + x * x;
            }
        }
        prev = cur;
        best = Math.min(best, prev[n]);
    }
    return best;
}

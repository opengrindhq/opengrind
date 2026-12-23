/**
 * @param {number} k
 * @param {number} w
 * @param {number[]} profits
 * @param {number[]} capital
 * @return {number}
 */
function findMaximizedCapital(k, w, profits, capital) {
    const n = profits.length;
    const projects = capital.map((need, i) => [need, profits[i]]).sort((a, b) => a[0] - b[0]);  // least cash needed first
    const affordable = [];  // a max-heap of profits: the largest is at the front
    const push = (value) => {
        affordable.push(value);
        let i = affordable.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (affordable[parent] >= affordable[i]) break;
            [affordable[parent], affordable[i]] = [affordable[i], affordable[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = affordable[0];
        const last = affordable.pop();
        if (affordable.length > 0) {
            affordable[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
                let big = i;
                if (l < affordable.length && affordable[l] > affordable[big]) big = l;
                if (r < affordable.length && affordable[r] > affordable[big]) big = r;
                if (big === i) break;
                [affordable[big], affordable[i]] = [affordable[i], affordable[big]];
                i = big;
            }
        }
        return top;
    };
    let joined = 0;  // how many projects have joined the heap so far
    let cash = w;
    for (let round = 0; round < k; round++) {
        while (joined < n && projects[joined][0] <= cash) {
            const profit = projects[joined][1];
            push(profit);
            joined++;
        }
        if (affordable.length === 0) break;
        const best = pop();
        cash += best;
    }
    return cash;
}

/**
 * @param {number[]} pizzas
 * @return {number}
 */
function maxWeight(pizzas) {
    const ranked = [...pizzas].sort((a, b) => b - a);
    const days = Math.floor(ranked.length / 4);
    const oddDays = Math.floor((days + 1) / 2);
    const evenDays = Math.floor(days / 2);
    // best[odd][even]: the largest gain from that many odd and even days, in any order.
    const best = Array.from({ length: oddDays + 1 }, () => new Array(evenDays + 1).fill(0));
    for (let odd = 0; odd <= oddDays; odd++) {
        for (let even = 0; even <= evenDays; even++) {
            const used = odd + 2 * even; // an odd day uses one heavy pizza, an even day two
            if (used === 0) {
                continue;
            }
            const gain = ranked[used - 1]; // the last day gains the last heavy pizza used
            let before;
            if (odd === 0) {
                before = best[odd][even - 1];
            } else if (even === 0) {
                before = best[odd - 1][even];
            } else {
                const oddLast = best[odd - 1][even];
                const evenLast = best[odd][even - 1];
                before = Math.max(oddLast, evenLast);
            }
            const total = before + gain;
            best[odd][even] = total;
        }
    }
    return best[oddDays][evenDays];
}

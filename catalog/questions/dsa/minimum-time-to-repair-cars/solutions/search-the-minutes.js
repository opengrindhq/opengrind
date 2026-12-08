/**
 * @param {number[]} ranks
 * @param {number} cars
 * @return {number}
 */
function repairCars(ranks, cars) {
    // Count mechanics by rank: there are at most 100 ranks, however many mechanics there are.
    const count = new Array(101).fill(0);
    let fastest = 100;
    for (const r of ranks) {
        count[r]++;
        fastest = Math.min(fastest, r);
    }
    const isqrt = (x) => {
        let s = Math.floor(Math.sqrt(x));
        while (s * s > x) s--;
        while ((s + 1) * (s + 1) <= x) s++;
        return s;
    };
    let low = 0, high = fastest * cars * cars;  // the fastest mechanic doing every car alone always works
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        let done = 0;
        for (let r = 1; r <= 100; r++) {
            if (count[r] > 0) done += count[r] * isqrt(Math.floor(mid / r));
        }
        if (done >= cars) high = mid;
        else low = mid + 1;
    }
    return low;
}

function minDayToBuyAll(counts, offerDays, offerTypes) {
    const total = counts.reduce((a, b) => a + b, 0);
    const enough = (day) => {
        const need = 2 * total - day;
        if (need <= 0) return true;
        const best = new Array(counts.length).fill(0);
        for (let j = 0; j < offerDays.length; j++) {
            if (offerDays[j] <= day && offerDays[j] > best[offerTypes[j]]) best[offerTypes[j]] = offerDays[j];
        }
        const events = [];
        for (let c = 0; c < counts.length; c++) {
            if (best[c] > 0) events.push([best[c], counts[c]]);
        }
        events.sort((a, b) => b[0] - a[0]);
        let cur = day, pool = 0, sale = 0;
        for (const [d, amount] of events) {
            const k = Math.min(pool, cur - d);
            sale += k;
            pool -= k;
            pool += amount;
            cur = d;
        }
        sale += Math.min(pool, cur);
        return sale >= need;
    };
    let lo = 1, hi = 2 * total;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (enough(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}

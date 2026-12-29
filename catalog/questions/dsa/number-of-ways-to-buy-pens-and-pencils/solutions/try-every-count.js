function waysToBuyPensPencils(total, cost1, cost2) {
    // Try every pair of counts, one pair at a time, and count the pairs that fit.
    let ways = 0;
    let pens = 0;
    while (pens * cost1 <= total) {
        let pencils = 0;
        let price = pens * cost1;
        while (price <= total) {
            ways++;
            pencils++;
            price += cost2;
        }
        pens++;
    }
    return ways;
}

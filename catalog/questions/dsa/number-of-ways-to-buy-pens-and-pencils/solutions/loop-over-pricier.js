function waysToBuyPensPencils(total, cost1, cost2) {
    // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
    const pricier = Math.max(cost1, cost2), cheaper = Math.min(cost1, cost2);
    let ways = 0;
    for (let spent = 0; spent <= total; spent += pricier) {
        ways += Math.floor((total - spent) / cheaper) + 1;
    }
    return ways;
}

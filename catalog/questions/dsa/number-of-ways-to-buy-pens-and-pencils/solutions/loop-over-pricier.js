function waysToBuyPensPencils(total, cost1, cost2) {
    // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
    const pricier = Math.max(cost1, cost2), cheaper = Math.min(cost1, cost2);
    let ways = 0;
    let spent = 0;
    while (spent <= total) {
        const left = total - spent;
        const most = Math.floor(left / cheaper);
        const choices = most + 1;  // 0, 1, ... up to `most` of the cheaper item
        ways += choices;
        spent += pricier;
    }
    return ways;
}

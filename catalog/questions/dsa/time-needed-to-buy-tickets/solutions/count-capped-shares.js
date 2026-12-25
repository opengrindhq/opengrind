function timeRequiredToBuy(tickets, k) {
    const target = tickets[k];
    let total = 0;
    for (let i = 0; i < tickets.length; i++) {
        const t = tickets[i];
        // Anyone behind k misses the last round: k buys before them in it and is done.
        const cap = i <= k ? target : target - 1;
        const share = Math.min(t, cap);
        total += share;
    }
    return total;
}

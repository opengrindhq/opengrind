function minMaxConnections(m, n) {
    const even = new Array(n).fill(0);  // houses in each colony, for the fewest landlines
    const tower = new Array(n).fill(0); // houses in each colony, for the most
    let least = 0, most = 0;
    for (let house = 1; house <= m; house++) {
        // Fewest: go round the colonies, so this one is never fuller than another.
        const turn = (house - 1) % n;
        const low = even[turn]; // one landline to each house already there
        least += low;
        even[turn]++;
        // Most: one house in each colony first, then everyone joins the first colony.
        const pick = house <= n ? house - 1 : 0;
        const high = tower[pick];
        most += high;
        tower[pick]++;
    }
    return [least, most];
}

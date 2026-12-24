function numPairsDivisibleBy60(time) {
    const counts = new Array(60).fill(0); // counts[s]: earlier songs that are s seconds past a whole minute
    let total = 0;
    for (const length of time) {
        const leftover = length % 60;
        const partner = (60 - leftover) % 60; // the last % 60 turns 60 into 0
        const found = counts[partner];
        total += found;
        counts[leftover]++; // after the lookup, so a song never pairs with itself
    }
    return total;
}

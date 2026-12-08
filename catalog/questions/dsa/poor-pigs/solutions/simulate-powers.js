function poorPigs(buckets, minutesToDie, minutesToTest) {
    const rounds = Math.floor(minutesToTest / minutesToDie);
    const states = rounds + 1;
    let pigs = 0;
    let total = 1;
    while (total < buckets) {
        total *= states;
        pigs++;
    }
    return pigs;
}

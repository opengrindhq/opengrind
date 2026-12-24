function numRescueBoats(people, limit) {
    const weights = [...people].sort((a, b) => a - b);
    let light = 0, heavy = weights.length - 1, boats = 0;
    while (light <= heavy) {
        const lightest = weights[light];
        const heaviest = weights[heavy];
        const total = lightest + heaviest;
        // The heaviest person always takes a boat; the lightest joins them only if the pair fits.
        if (total <= limit) light++;
        heavy--;
        boats++;
    }
    return boats;
}

function countCommittees(men, women) {
    // Picks in order, divided by the 6 orders each trio comes up in.
    const choose3 = n => n * (n - 1) * (n - 2) / 6;
    const total = choose3(men + women);
    const allMen = choose3(men);
    const allWomen = choose3(women);
    const mixed = total - allMen - allWomen;
    return mixed;
}

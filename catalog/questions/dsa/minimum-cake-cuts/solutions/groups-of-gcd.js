function minCuts(cakes, people) {
    let a = cakes, b = people;
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return people - a;
}

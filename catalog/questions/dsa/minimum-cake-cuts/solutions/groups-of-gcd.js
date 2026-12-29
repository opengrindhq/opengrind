function minCuts(cakes, people) {
    let a = cakes, b = people;
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    return people - a; // a is the number of equal groups
}

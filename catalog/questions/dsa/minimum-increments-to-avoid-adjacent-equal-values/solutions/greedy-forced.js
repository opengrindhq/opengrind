function minIncrements(values) {
    let cost = 0;
    let prev = values[0];
    for (let i = 1; i < values.length; i++) {
        const x = values[i];
        if (x === prev) {
            cost++;
            prev = x + 1;
        } else {
            prev = x;
        }
    }
    return cost;
}

function maxFinal(values) {
    const row = [...values];
    while (row.length > 1) {
        // An inner value at position 2 that adds nothing is taken out. Otherwise it joins position 0.
        const taken = row.length > 3 && row[2] <= 0 ? 2 : 1;
        const joined = row[taken - 1] + row[taken + 1];
        row.splice(taken - 1, 3, joined);
    }
    return row[0];
}

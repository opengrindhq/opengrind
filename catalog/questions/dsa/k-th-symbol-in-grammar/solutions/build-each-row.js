function kthGrammar(n, k) {
    let row = [0];
    for (let made = 2; made <= n; made++) {
        const built = [];
        for (const symbol of row) {
            built.push(symbol);      // the first of the pair is a copy
            built.push(1 - symbol);  // the second is the opposite
        }
        row = built;
    }
    return row[k - 1];
}

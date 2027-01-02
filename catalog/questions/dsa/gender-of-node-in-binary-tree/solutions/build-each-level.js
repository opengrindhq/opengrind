function nodeGender(n, k) {
    let row = ['M'];
    for (let level = 2; level <= n; level++) {
        const built = [];
        for (const parent of row) {
            built.push(parent);  // the left child is the same
            built.push(parent === 'M' ? 'F' : 'M');  // the right child is the opposite
        }
        row = built;
    }
    return row[k - 1];
}

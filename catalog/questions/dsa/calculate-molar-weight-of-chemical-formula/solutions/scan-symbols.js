function calculateWeight(formula) {
    let total = 0;
    let i = 0;
    const n = formula.length;
    while (i < n) {
        const letter = formula[i];
        const weight = letter === 'C' ? 12 : letter === 'H' ? 1 : 16;
        i++;
        let count = 1;
        if (i < n && formula[i] >= '0' && formula[i] <= '9') {
            count = Number(formula[i]);
            i++;
        }
        const added = weight * count;
        total += added;
    }
    return total;
}

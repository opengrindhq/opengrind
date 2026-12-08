function calculateWeight(formula) {
    let total = 0;
    let i = 0;
    const n = formula.length;
    while (i < n) {
        const c = formula[i];
        const weight = c === 'C' ? 12 : c === 'H' ? 1 : 16;
        i++;
        let count = 1;
        if (i < n && formula[i] >= '0' && formula[i] <= '9') {
            count = Number(formula[i]);
            i++;
        }
        total += weight * count;
    }
    return total;
}

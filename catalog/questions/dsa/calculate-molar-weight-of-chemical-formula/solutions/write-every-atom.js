function calculateWeight(formula) {
    const atoms = [];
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
        for (let k = 0; k < count; k++) {
            atoms.push(weight);
        }
    }
    let total = 0;
    for (const atom of atoms) {
        total += atom;
    }
    return total;
}

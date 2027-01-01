// Adds the atoms of every molecule on one side to that side's totals.
function addSide(molecules, totals) {
    for (const molecule of molecules) {
        let i = 0;
        let coefficient = 0;
        while (i < molecule.length && /[0-9]/.test(molecule[i])) {
            coefficient = coefficient * 10 + Number(molecule[i]);
            i++;
        }
        if (coefficient === 0) coefficient = 1;  // no number in front means one molecule
        while (i < molecule.length) {
            const start = i;
            i++;
            while (i < molecule.length && /[a-z]/.test(molecule[i])) i++;
            const element = molecule.slice(start, i);
            let count = 0;
            while (i < molecule.length && /[0-9]/.test(molecule[i])) {
                count = count * 10 + Number(molecule[i]);
                i++;
            }
            if (count === 0) count = 1;  // no number after the name means one atom
            const atoms = coefficient * count;
            totals.set(element, (totals.get(element) || 0) + atoms);
        }
    }
}

function sameTotals(a, b) {
    if (a.size !== b.size) return false;
    for (const [element, total] of a) {
        if (b.get(element) !== total) return false;
    }
    return true;
}

function isBalanced(equation) {
    const [left, right] = equation.replace(/ /g, '').split('=');
    const leftMolecules = left.split('+');
    const rightMolecules = right.split('+');
    const leftTotals = new Map();
    const rightTotals = new Map();
    addSide(leftMolecules, leftTotals);
    addSide(rightMolecules, rightTotals);
    return sameTotals(leftTotals, rightTotals);
}

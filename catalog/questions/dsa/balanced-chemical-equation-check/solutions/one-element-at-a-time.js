// Adds an entry to entries for every element name on one side, with its atoms.
function readSide(molecules, entries) {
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
            entries.push([element, atoms]);
        }
    }
}

function totalOf(element, entries) {
    let total = 0;
    for (const [name, atoms] of entries) {
        if (name === element) total += atoms;
    }
    return total;
}

function isBalanced(equation) {
    const [left, right] = equation.replace(/ /g, '').split('=');
    const leftMolecules = left.split('+');
    const rightMolecules = right.split('+');
    const leftEntries = [];
    const rightEntries = [];
    readSide(leftMolecules, leftEntries);
    readSide(rightMolecules, rightEntries);
    const elements = new Set();  // each name once
    for (const [name] of leftEntries) elements.add(name);
    for (const [name] of rightEntries) elements.add(name);
    for (const element of elements) {
        const leftTotal = totalOf(element, leftEntries);
        const rightTotal = totalOf(element, rightEntries);
        if (leftTotal !== rightTotal) return false;
    }
    return true;
}

function sideCounts(side) {
    const counts = new Map();
    for (const molecule of side.split('+')) {
        let i = 0;
        let coefficient = 0;
        while (i < molecule.length && /[0-9]/.test(molecule[i])) {
            coefficient = coefficient * 10 + Number(molecule[i]);
            i++;
        }
        if (coefficient === 0) coefficient = 1;
        while (i < molecule.length) {
            let element = molecule[i++];
            while (i < molecule.length && /[a-z]/.test(molecule[i])) {
                element += molecule[i++];
            }
            let count = 0;
            while (i < molecule.length && /[0-9]/.test(molecule[i])) {
                count = count * 10 + Number(molecule[i]);
                i++;
            }
            if (count === 0) count = 1;
            counts.set(element, (counts.get(element) || 0) + coefficient * count);
        }
    }
    return counts;
}

function sameCounts(a, b) {
    if (a.size !== b.size) return false;
    for (const [element, total] of a) {
        if (b.get(element) !== total) return false;
    }
    return true;
}

function isBalanced(equation) {
    const compact = equation.replace(/ /g, '');
    const eq = compact.indexOf('=');
    return sameCounts(sideCounts(compact.substring(0, eq)), sideCounts(compact.substring(eq + 1)));
}

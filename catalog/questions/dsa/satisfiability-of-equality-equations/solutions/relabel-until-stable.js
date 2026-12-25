function equationsPossible(equations) {
    const label = Array.from({ length: 26 }, (_, i) => i);
    let changed = true;
    while (changed) {
        changed = false;
        for (const eq of equations) {
            if (eq[1] !== '=') continue;
            const x = eq.charCodeAt(0) - 97, y = eq.charCodeAt(3) - 97;
            if (label[x] !== label[y]) {
                const newLabel = label[x], oldLabel = label[y];
                for (let i = 0; i < 26; i++) {
                    if (label[i] === oldLabel) label[i] = newLabel; // the whole group moves
                }
                changed = true;
            }
        }
    }
    for (const eq of equations) {
        if (eq[1] === '!') {
            const x = eq.charCodeAt(0) - 97, y = eq.charCodeAt(3) - 97;
            const labelX = label[x], labelY = label[y];
            if (labelX === labelY) return false;
        }
    }
    return true;
}

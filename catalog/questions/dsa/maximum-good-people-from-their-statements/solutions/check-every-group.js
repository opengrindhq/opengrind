/**
 * @param {number[][]} statements
 * @return {number}
 */
function maximumGood(statements) {
    const n = statements.length;
    // Bit j of saysGood[i] is set when person i calls person j good. saysBad works the same way.
    const saysGood = new Array(n).fill(0);
    const saysBad = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (statements[i][j] === 1) saysGood[i] |= 1 << j;
            else if (statements[i][j] === 0) saysBad[i] |= 1 << j;
        }
    }
    let best = 0;
    for (let group = 0; group < (1 << n); group++) {
        let size = 0;
        for (let g = group; g; g >>= 1) size += g & 1;
        if (size <= best) continue;
        let ok = true;
        for (let i = 0; i < n && ok; i++) {
            if ((group >> i) & 1) {
                // A good person's claims must all hold for this group.
                const praised = saysGood[i], accused = saysBad[i];
                const leftOut = praised & ~group;  // called good, but not in the group
                const letIn = accused & group;  // called bad, but in the group
                if (leftOut || letIn) ok = false;
            }
        }
        if (ok) best = size;
    }
    return best;
}

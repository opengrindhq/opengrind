function maxA(n) {
    const result = most(n);
    return result;
}

function most(presses) {
    let best = presses; // type an A with every press
    // The last copy happens after `start` presses. Leave room for select, copy and one paste.
    for (let start = 1; start <= presses - 3; start++) {
        const copies = presses - start - 1; // the text already there, plus one for each paste
        const kept = most(start);
        const made = kept * copies;
        best = Math.max(best, made);
    }
    return best;
}

/**
 * @param {string} s
 * @return {number}
 */
function minSwaps(s) {
    const n = s.length;
    let ones = 0;
    for (const ch of s) {
        if (ch === "1") ones++;
    }
    let best = -1;
    for (const first of ["0", "1"]) {
        // The alternating string of this length that starts with `first`.
        const other = first === "0" ? "1" : "0";
        const target = [];
        for (let i = 0; i < n; i++) {
            target.push(i % 2 === 0 ? first : other);
        }
        // A swap never changes how many ones there are, so this form is out of reach.
        if (target.filter((ch) => ch === "1").length !== ones) continue;
        const row = [...s];
        const onesToMove = [];
        const zerosToMove = [];
        for (let i = 0; i < n; i++) {
            if (row[i] === "1" && target[i] === "0") onesToMove.push(i);
            if (row[i] === "0" && target[i] === "1") zerosToMove.push(i);
        }
        let swaps = 0;
        // Both lists have the same length, because the form has as many ones as s.
        while (onesToMove.length > 0) {
            const i = onesToMove.pop();
            const j = zerosToMove.pop();
            [row[i], row[j]] = [row[j], row[i]];
            swaps++;
        }
        if (best < 0 || swaps < best) best = swaps;
    }
    return best;
}

function minimumSum(num) {
    const digits = String(num);
    let best = Infinity;
    for (let a = 0; a < 4; a++) {
        for (let b = 0; b < 4; b++) {
            for (let c = 0; c < 4; c++) {
                if (a === b || a === c || b === c) continue;
                const d = 6 - a - b - c;  // the one position left
                const order = digits[a] + digits[b] + digits[c] + digits[d];
                for (let cut = 1; cut <= 3; cut++) {
                    // The digits before the cut make one number, and the rest make the other.
                    const new1 = Number(order.slice(0, cut));
                    const new2 = Number(order.slice(cut));
                    const total = new1 + new2;
                    best = Math.min(best, total);
                }
            }
        }
    }
    return best;
}

function maxScore(points, m) {
    const n = points.length;
    const NONE = -Infinity;  // a pick that isn't possible
    const cap = m + 1;       // a cell needing more than m landings can never get them
    let top = 0;
    for (const p of points) top = Math.max(top, p);
    // Division of integers up to about 10^15 can round in floating point, so correct the quotient exactly.
    const ceilDiv = (a, b) => {
        let q = Math.floor(a / b);
        while (q * b < a) q++;
        while ((q - 1) * b >= a) q--;
        return q;
    };

    const fits = (target) => {
        // landings each cell needs, then what the straight walk leaves short before the end and from it on
        const need = new Array(n), shortBefore = new Array(n), shortAfter = new Array(n);
        for (let i = 0; i < n; i++) {
            need[i] = Math.min(cap, ceilDiv(target, points[i]));
            shortBefore[i] = need[i] > 1 ? need[i] - 1 : 0;
            shortAfter[i] = need[i] > 2 ? need[i] - 2 : 0;
        }
        shortAfter[n - 1] = shortBefore[n - 1];
        // the heaviest pick with no two neighbours, on cells i to n - 1, with cell i skipped or taken
        const rightSkip = new Array(n + 1).fill(0), rightTake = new Array(n + 1).fill(NONE);
        for (let i = n - 1; i >= 0; i--) {
            rightSkip[i] = Math.max(rightSkip[i + 1], rightTake[i + 1]);
            rightTake[i] = shortAfter[i] + rightSkip[i + 1];
        }
        // the same for cells 0 to end - 1, with cell end - 1 skipped or taken
        let leftSkip = 0, leftTake = NONE;
        for (let end = 0; end < n; end++) {
            const straight = 2 * n - 1 - end;
            // neighbours end - 1 and end are never both taken
            const noneTaken = leftSkip + rightSkip[end];
            const leftTaken = leftTake + rightSkip[end];
            const rightTaken = leftSkip + rightTake[end];
            const bounces = Math.max(noneTaken, leftTaken, rightTaken);
            const moves = straight + 2 * bounces;
            if (moves <= m) return true;
            const nextSkip = Math.max(leftSkip, leftTake);
            const own = shortBefore[end]; // the cell at the end joins the left side
            const nextTake = leftSkip + own;
            leftSkip = nextSkip;
            leftTake = nextTake;
        }
        return false;
    };

    let lo = 0, hi = Math.floor((m * top) / n) + 2;  // the lowest score never beats the average
    while (hi - lo > 1) {
        const mid = Math.floor((lo + hi) / 2);
        if (fits(mid)) lo = mid;
        else hi = mid;
    }
    return lo;
}

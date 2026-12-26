function minPaintTime(painters, boards, unitTime) {
    // The longest board goes to one painter, so no smaller cap can work. The sum of all the boards always does.
    let cap = Math.max(...boards);
    while (true) {
        // Fill each painter in turn. A board opens a new painter only when it would push the open one over the cap.
        const runs = [[]];
        const totals = [0];
        for (const board of boards) {
            const before = totals[totals.length - 1];
            const grown = before + board;
            if (grown > cap) {
                runs.push([board]);
                totals.push(board);
            } else {
                runs[runs.length - 1].push(board);
                totals[totals.length - 1] = grown;
            }
        }
        const needed = runs.length;
        if (needed <= painters) {
            // The product can pass 2^53, so multiply as BigInt.
            return Number((BigInt(cap) * BigInt(unitTime)) % 10000003n);
        }
        cap++;
    }
}

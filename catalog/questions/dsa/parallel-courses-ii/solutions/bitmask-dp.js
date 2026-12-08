function popcount(x) {
    let count = 0;
    while (x) {
        x &= x - 1;
        count++;
    }
    return count;
}

function minNumberOfSemesters(n, relations, k) {
    const need = new Array(n).fill(0);
    for (const [before, after] of relations) need[after - 1] |= 1 << (before - 1);
    const full = (1 << n) - 1;
    const unreached = n + 1;
    const best = new Array(1 << n).fill(unreached);
    best[0] = 0;
    for (let done = 0; done < (1 << n); done++) {
        if (best[done] === unreached) continue;
        let open = 0;
        for (let c = 0; c < n; c++) {
            if (!((done >> c) & 1) && (need[c] & done) === need[c]) open |= 1 << c;
        }
        const take = Math.min(k, popcount(open));
        for (let pick = open; pick > 0; pick = (pick - 1) & open) {
            if (popcount(pick) !== take) continue;
            const after = done | pick;
            if (best[done] + 1 < best[after]) best[after] = best[done] + 1;
        }
    }
    return best[full];
}

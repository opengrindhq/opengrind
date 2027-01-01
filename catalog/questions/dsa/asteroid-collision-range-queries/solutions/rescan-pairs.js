function countSurvivors(asteroids, lefts, rights) {
    const out = [];
    for (let k = 0; k < lefts.length; k++) {
        const l = lefts[k], r = rights[k];
        const seg = asteroids.slice(l, r + 1);
        while (true) {
            const before = seg.slice();
            const lost = []; // positions destroyed in this pass, the right one first
            for (let i = 0; i + 1 < before.length; i++) {
                if (before[i] > 0 && before[i + 1] < 0) {
                    const a = before[i], b = -before[i + 1];
                    if (a >= b) lost.push(i + 1);
                    if (a <= b) lost.push(i);
                    break;
                }
            }
            if (lost.length === 0) break;
            for (const j of lost) seg.splice(j, 1);
        }
        out.push(seg.length);
    }
    return out;
}

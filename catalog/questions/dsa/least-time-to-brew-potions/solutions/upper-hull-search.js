function upperHull(points) {
    const hull = [];
    for (const p of points) {
        while (hull.length >= 2) {
            const prev = hull[hull.length - 2], last = hull[hull.length - 1];
            // Below 0: last is above the straight line from prev to p, so it stays.
            const turn = (last[0] - prev[0]) * (p[1] - prev[1]) - (last[1] - prev[1]) * (p[0] - prev[0]);
            if (turn < 0) break;
            hull.pop();
        }
        hull.push(p);
    }
    return hull;
}

/**
 * @param {number[]} skill
 * @param {number[]} mana
 * @return {number}
 */
function minTime(skill, mana) {
    const n = skill.length, m = mana.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
    // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
    const hull = upperHull(skill.map((_, i) => [prefix[i], prefix[i + 1]]));
    let total = 0;
    for (let j = 0; j + 1 < m; j++) {
        const a = mana[j], b = mana[j + 1];
        // Along the hull, a * y - b * x rises while a step gains more than it costs, then falls.
        let lo = 0, hi = hull.length - 1;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const gain = a * (hull[mid + 1][1] - hull[mid][1]);
            const cost = b * (hull[mid + 1][0] - hull[mid][0]);
            if (gain <= cost) hi = mid;
            else lo = mid + 1;
        }
        const gap = a * hull[lo][1] - b * hull[lo][0];
        total += gap;
    }
    const lastPotion = prefix[n] * mana[m - 1];
    return total + lastPotion;
}

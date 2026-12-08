/**
 * @param {number[]} skill
 * @param {number[]} mana
 * @return {number}
 */
function minTime(skill, mana) {
    const n = skill.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
    // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
    const hx = [], hy = [];
    for (let i = 0; i < n; i++) {
        const x = prefix[i], y = prefix[i + 1];
        while (hx.length >= 2) {
            const k = hx.length;
            const cross = (hx[k - 1] - hx[k - 2]) * (y - hy[k - 2]) - (hy[k - 1] - hy[k - 2]) * (x - hx[k - 2]);
            if (cross < 0) break;
            hx.pop();
            hy.pop();
        }
        hx.push(x);
        hy.push(y);
    }
    let total = 0;
    const m = mana.length;
    for (let j = 0; j + 1 < m; j++) {
        const a = mana[j], b = mana[j + 1];
        let lo = 0, hi = hx.length - 1;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const dx = hx[mid + 1] - hx[mid], dy = hy[mid + 1] - hy[mid];
            if (a * dy <= b * dx) hi = mid;
            else lo = mid + 1;
        }
        total += a * hy[lo] - b * hx[lo];
    }
    return total + prefix[n] * mana[m - 1];
}

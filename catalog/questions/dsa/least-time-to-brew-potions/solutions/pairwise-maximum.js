/**
 * @param {number[]} skill
 * @param {number[]} mana
 * @return {number}
 */
function minTime(skill, mana) {
    const n = skill.length, m = mana.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
    let total = 0;
    for (let j = 0; j + 1 < m; j++) {
        const a = mana[j], b = mana[j + 1];
        let gap = 0;
        for (let i = 0; i < n; i++) {
            // Each time is counted from its own potion's start.
            const leaves = a * prefix[i + 1];
            const arrives = b * prefix[i];
            const need = leaves - arrives;
            gap = Math.max(gap, need);
        }
        total += gap;
    }
    return total + prefix[n] * mana[m - 1];
}

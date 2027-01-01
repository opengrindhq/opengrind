/**
 * @param {number[]} security
 * @param {number} time
 * @return {number[]}
 */
function goodDaysToRobBank(security, time) {
    const n = security.length;
    const falling = new Array(n).fill(0);
    const rising = new Array(n).fill(0);
    // falling[i]: how many steps ending at day i never rise.
    for (let i = 1; i < n; i++) {
        if (security[i - 1] >= security[i]) falling[i] = falling[i - 1] + 1;
    }
    // rising[i]: how many steps starting at day i never fall.
    for (let i = n - 2; i >= 0; i--) {
        if (security[i] <= security[i + 1]) rising[i] = rising[i + 1] + 1;
    }
    const days = [];
    for (let i = 0; i < n; i++) {
        if (falling[i] >= time && rising[i] >= time) days.push(i);
    }
    return days;
}

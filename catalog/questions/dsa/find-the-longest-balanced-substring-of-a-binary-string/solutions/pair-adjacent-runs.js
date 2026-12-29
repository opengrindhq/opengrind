/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestBalancedSubstring(s) {
    const runs = []; // the blocks of equal characters, each as [character, length]
    for (const ch of s) {
        const last = runs.length - 1;
        if (last >= 0 && runs[last][0] === ch) {
            runs[last][1]++;
        } else {
            runs.push([ch, 1]);
        }
    }
    let best = 0;
    for (let i = 0; i + 1 < runs.length; i++) {
        const [leftCh, leftLen] = runs[i];
        const [rightCh, rightLen] = runs[i + 1];
        if (leftCh === '0' && rightCh === '1') {
            const shorter = Math.min(leftLen, rightLen);
            best = Math.max(best, 2 * shorter);
        }
    }
    return best;
}

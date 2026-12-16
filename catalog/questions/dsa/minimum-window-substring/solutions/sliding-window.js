/**
 * @param {string} s
 * @param {string} t
 * @return {string}
 */
function minWindow(s, t) {
    const need = new Map(); // above zero: copies the window still owes; below zero: spare copies in it
    for (const ch of t) {
        need.set(ch, (need.get(ch) || 0) + 1);
    }
    let missing = t.length;
    let bestStart = 0, bestLen = Infinity, left = 0;
    for (let right = 0; right < s.length; right++) {
        const ch = s[right];
        if ((need.get(ch) || 0) > 0) {
            missing--;
        }
        need.set(ch, (need.get(ch) || 0) - 1);
        if (missing === 0) {
            // Drop spare letters from the left while the window still holds everything.
            while ((need.get(s[left]) || 0) < 0) {
                const spare = s[left];
                need.set(spare, need.get(spare) + 1);
                left++;
            }
            const length = right - left + 1;
            if (length < bestLen) {
                bestStart = left;
                bestLen = length;
            }
            // Give up one needed letter, so the window is incomplete again.
            const dropped = s[left];
            need.set(dropped, need.get(dropped) + 1);
            missing++;
            left++;
        }
    }
    return bestLen === Infinity ? "" : s.substring(bestStart, bestStart + bestLen);
}

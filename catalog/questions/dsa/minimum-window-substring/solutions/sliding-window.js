function minWindow(s, t) {
    const need = new Map();  // positive: letters still missing; negative: spare copies in the window
    for (const ch of t) {
        need.set(ch, (need.get(ch) || 0) + 1);
    }
    let missing = t.length;
    let bestStart = 0, bestLen = Infinity, left = 0;
    for (let right = 0; right < s.length; right++) {
        const c = s[right];
        if ((need.get(c) || 0) > 0) {
            missing--;
        }
        need.set(c, (need.get(c) || 0) - 1);
        if (missing === 0) {
            while ((need.get(s[left]) || 0) < 0) {
                need.set(s[left], need.get(s[left]) + 1);
                left++;
            }
            if (right - left + 1 < bestLen) {
                bestLen = right - left + 1;
                bestStart = left;
            }
            need.set(s[left], need.get(s[left]) + 1);
            missing++;
            left++;
        }
    }
    return bestLen === Infinity ? "" : s.substring(bestStart, bestStart + bestLen);
}

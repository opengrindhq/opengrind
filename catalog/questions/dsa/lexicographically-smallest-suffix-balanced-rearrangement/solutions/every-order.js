/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function balancedRearrangement(s, k) {
    const letters = [...new Set(s)].sort();
    const left = letters.map(c => s.split(c).length - 1);

    function isGood(order) {
        const counts = letters.map(() => 0);
        for (let i = order.length - 1; i >= 0; i--) {
            counts[letters.indexOf(order[i])]++;
            const gap = Math.max(...counts) - Math.min(...counts);
            if (gap > k) return false;
        }
        return true;
    }

    function place(order) {
        if (order.length === s.length) return isGood(order) ? order : "";
        for (let i = 0; i < letters.length; i++) {
            if (left[i] > 0) {
                left[i]--;
                const found = place(order + letters[i]);
                left[i]++;
                if (found) return found;
            }
        }
        return "";
    }

    return place("") || "-1";
}

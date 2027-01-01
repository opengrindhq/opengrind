/**
 * @param {string} s
 * @param {string} target
 * @return {boolean}
 */
function makeStringsEqual(s, target) {
    const n = s.length;
    const reached = new Set([s]);
    const waiting = [s];
    for (let front = 0; front < waiting.length; front++) {
        const current = waiting[front];
        if (current === target) return true;
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < n; j++) {
                if (i === j) continue;
                const bits = current.split("");
                bits[i] = current[i] === "1" || current[j] === "1" ? "1" : "0"; // OR
                bits[j] = current[i] !== current[j] ? "1" : "0"; // XOR
                const moved = bits.join("");
                if (!reached.has(moved)) {
                    reached.add(moved);
                    waiting.push(moved);
                }
            }
        }
    }
    return false;
}

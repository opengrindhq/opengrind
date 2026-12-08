/**
 * @param {string[]} deadends
 * @param {string} target
 * @return {number}
 */
function openLock(deadends, target) {
    const blocked = new Set(deadends);
    if (blocked.has("0000")) return -1;
    const turns = new Map([["0000", 0]]);
    const queue = ["0000"];
    for (let head = 0; head < queue.length; head++) {
        const code = queue[head];
        if (code === target) return turns.get(code);
        for (let wheel = 0; wheel < 4; wheel++) {
            for (const step of [1, 9]) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                const digit = Number(code[wheel]);
                const next = code.slice(0, wheel) + String((digit + step) % 10) + code.slice(wheel + 1);
                if (turns.has(next) || blocked.has(next)) continue;
                turns.set(next, turns.get(code) + 1);
                queue.push(next);
            }
        }
    }
    return -1;
}

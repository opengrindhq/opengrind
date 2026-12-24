/**
 * @param {number} startValue
 * @param {number} target
 * @return {number}
 */
function brokenCalc(startValue, target) {
    // No shortest route climbs past twice the larger number, so the search stops there.
    const limit = 2 * Math.max(startValue, target);
    const dist = new Map([[startValue, 0]]);
    const queue = [startValue];
    // Reading along the list with an index keeps each step cheap: shift() would move every item.
    for (let front = 0; front < queue.length; front++) {
        const value = queue[front];
        const presses = dist.get(value);
        if (value === target) {
            return presses;
        }
        const doubled = value * 2;
        const lowered = value - 1;
        for (const nxt of [doubled, lowered]) {
            if (nxt >= 0 && nxt <= limit && !dist.has(nxt)) {
                dist.set(nxt, presses + 1);
                queue.push(nxt);
            }
        }
    }
    return -1;
}

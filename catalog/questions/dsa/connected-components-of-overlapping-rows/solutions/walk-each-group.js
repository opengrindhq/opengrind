/**
 * @param {number[][]} properties
 * @param {number} k
 * @return {number}
 */
function numberOfComponents(properties, k) {
    const n = properties.length;
    const groupOf = new Array(n).fill(0);  // 0 means no walk has reached the row yet
    let groups = 0;
    for (let start = 0; start < n; start++) {
        if (groupOf[start] !== 0) continue;
        groups++;
        groupOf[start] = groups;
        const waiting = [start];
        while (waiting.length > 0) {
            const row = waiting.shift();
            const found = [];  // the new rows this row leads to
            for (let other = 0; other < n; other++) {
                if (groupOf[other] !== 0) continue;
                const shared = [];
                for (const value of properties[row]) {
                    // A repeat of a value already in shared counts once.
                    if (properties[other].includes(value) && !shared.includes(value)) {
                        shared.push(value);
                    }
                }
                if (shared.length >= k) {
                    groupOf[other] = groups;
                    found.push(other);
                }
            }
            waiting.push(...found);
        }
    }
    return groups;
}

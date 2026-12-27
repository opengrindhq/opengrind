/**
 * @param {number[]} pages
 * @param {number} capacity
 * @return {number}
 */
function lruPageFaults(pages, capacity) {
    const lastUsed = new Map(); // page in memory -> position of its last request
    let faults = 0;
    for (let i = 0; i < pages.length; i++) {
        const page = pages[i];
        if (!lastUsed.has(page)) {
            faults++;
            if (lastUsed.size === capacity) {
                let oldest = -1;
                let oldestUse = i;
                for (const [held, use] of lastUsed) {
                    if (use < oldestUse) {
                        oldest = held;
                        oldestUse = use;
                    }
                }
                lastUsed.delete(oldest);
            }
        }
        lastUsed.set(page, i);
    }
    return faults;
}

/**
 * @param {number[]} pages
 * @param {number} capacity
 * @return {number}
 */
function lruPageFaults(pages, capacity) {
    const memory = new Map(); // unused longest first, just used last
    let faults = 0;
    for (const page of pages) {
        if (memory.has(page)) {
            memory.delete(page);
            memory.set(page, true);
        } else {
            faults++;
            if (memory.size === capacity) {
                const oldest = memory.keys().next().value;
                memory.delete(oldest);
            }
            memory.set(page, true);
        }
    }
    return faults;
}

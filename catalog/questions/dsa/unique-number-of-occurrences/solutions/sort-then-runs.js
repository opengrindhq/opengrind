/**
 * @param {number[]} arr
 * @return {boolean}
 */
function uniqueOccurrences(arr) {
    const ordered = [...arr].sort((a, b) => a - b);  // a sorted copy: equal values end up side by side
    const counts = [];
    let run = 0;
    for (let i = 0; i < ordered.length; i++) {
        const value = ordered[i];
        run++;
        // The run is over at the end of the copy, or when the next value differs.
        if (i + 1 === ordered.length || ordered[i + 1] !== value) {
            counts.push(run);
            run = 0;
        }
    }
    return new Set(counts).size === counts.length;
}

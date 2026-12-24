/**
 * @param {number[][]} clips
 * @param {number} time
 * @return {number}
 */
function videoStitching(clips, time) {
    const chosen = [];

    function anySetCovers(size, next) {
        if (chosen.length === size) {
            const reach = coveredTo(chosen);
            return reach >= time;
        }
        // Stop early enough to leave as many clips as the set still needs.
        const needed = size - chosen.length;
        for (let i = next; i + needed <= clips.length; i++) {
            chosen.push(clips[i]);
            if (anySetCovers(size, i + 1)) {
                return true;
            }
            chosen.pop();
        }
        return false;
    }

    // Try every set of clips, smallest sets first, and return the first size that covers the event.
    for (let size = 1; size <= clips.length; size++) {
        if (anySetCovers(size, 0)) {
            return size;
        }
    }
    return -1;
}

// How far these clips cover from 0 without a gap. Sorts a copy, so the set stays as it was.
function coveredTo(chosen) {
    let reach = 0;
    for (const [start, end] of [...chosen].sort((a, b) => a[0] - b[0])) {
        if (start > reach) {
            break;
        }
        reach = Math.max(reach, end);
    }
    return reach;
}

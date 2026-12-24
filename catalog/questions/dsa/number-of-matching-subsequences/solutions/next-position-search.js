/**
 * @param {string} s
 * @param {string[]} words
 * @return {number}
 */
function numMatchingSubseq(s, words) {
    const letterIndex = (c) => c.charCodeAt(0) - 97;
    // Where each letter sits in s, in order.
    const positions = Array.from({ length: 26 }, () => []);
    for (let i = 0; i < s.length; i++) {
        positions[letterIndex(s[i])].push(i);
    }

    let count = 0;
    for (const word of words) {
        let at = -1;
        let found = true;
        for (const ch of word) {
            const spots = positions[letterIndex(ch)];
            const k = firstAfter(spots, at);
            if (k === spots.length) {
                found = false;
                break;
            }
            at = spots[k];
        }
        if (found) {
            count++;
        }
    }
    return count;
}

// The place in spots of the first value above at, or spots.length when there is none.
function firstAfter(spots, at) {
    let low = 0;
    let high = spots.length;
    while (low < high) {
        const mid = (low + high) >> 1;
        if (spots[mid] <= at) {
            low = mid + 1;
        } else {
            high = mid;
        }
    }
    return low;
}

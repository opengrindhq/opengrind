/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function minSteps(s, t) {
    const counts = new Array(26).fill(0); // one count for each letter, a to z
    for (const letter of s) {
        const slot = letter.charCodeAt(0) - 97;
        counts[slot]++; // s has one more of this letter
    }
    for (const letter of t) {
        const slot = letter.charCodeAt(0) - 97;
        counts[slot]--; // t has one to match it
    }
    return addGaps(counts);
}

function addGaps(counts) {
    let steps = 0;
    for (const letter of "abcdefghijklmnopqrstuvwxyz") {
        const slot = letter.charCodeAt(0) - 97;
        const count = counts[slot];
        if (count !== 0) {
            const gap = Math.abs(count); // append this letter gap times to the string that has fewer
            steps += gap;
        }
    }
    return steps;
}

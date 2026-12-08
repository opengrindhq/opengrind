/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function minSteps(s, t) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    for (const ch of t) counts[ch.charCodeAt(0) - 97]--;
    // Each letter's gap is closed one step at a time, whichever string the step goes into.
    let steps = 0;
    for (const c of counts) steps += Math.abs(c);
    return steps;
}

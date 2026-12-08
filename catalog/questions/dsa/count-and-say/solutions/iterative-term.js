/**
 * @param {number} n
 * @return {string}
 */
function countAndSay(n) {
    let term = "1";
    for (let step = 1; step < n; step++) {
        let next = "";
        let i = 0;
        while (i < term.length) {
            // Count the run of equal digits starting at i.
            let j = i;
            while (j < term.length && term[j] === term[i]) j++;
            next += (j - i) + term[i];
            i = j;
        }
        term = next;
    }
    return term;
}

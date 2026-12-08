/**
 * @param {string} s
 * @return {number}
 */
function minAddToMakeValid(s) {
    let waiting = 0;   // opening brackets still waiting for a closing partner
    let inserted = 0;  // closing brackets that found nothing waiting
    for (const ch of s) {
        if (ch === "(") {
            waiting++;
        } else if (waiting > 0) {
            waiting--;
        } else {
            inserted++;
        }
    }
    return inserted + waiting;
}

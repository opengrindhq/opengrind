/**
 * @param {string} s
 * @return {boolean}
 */
function checkValidString(s) {
    const stars = s.split("*").length - 1;
    const picks = new Array(stars).fill("("); // picks[k] is how the k-th star is read; "" is nothing
    while (true) {
        let k = 0;
        let depth = 0;
        const depths = []; // how many brackets are open after each character
        let balanced = true;
        for (let ch of s) {
            if (ch === "*") {
                ch = picks[k];
                k++;
            }
            if (ch === "(") {
                depth++;
            } else if (ch === ")") {
                depth--;
            }
            depths.push(depth);
            if (depth < 0) { // a close bracket with nothing to close
                balanced = false;
                break;
            }
        }
        if (balanced && depth === 0) {
            return true;
        }
        // The next combination: change the last star that has a reading left, and restart those after it.
        let last = stars - 1;
        while (last >= 0 && picks[last] === "") {
            picks[last] = "(";
            last--;
        }
        if (last < 0) {
            return false;
        }
        picks[last] = picks[last] === "(" ? ")" : "";
    }
}

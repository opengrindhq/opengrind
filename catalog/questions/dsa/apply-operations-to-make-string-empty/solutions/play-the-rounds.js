/**
 * Plays each round as the statement says and stops when a round would empty the string.
 * A deleted letter leaves an empty slot, so every other letter keeps its place.
 * @param {string} s
 * @return {string}
 */
function lastNonEmptyString(s) {
    let left = [...s];
    while (true) {
        const dropped = [];
        for (const letter of "abcdefghijklmnopqrstuvwxyz") {
            const at = left.indexOf(letter);
            if (at >= 0) dropped.push(at);
        }

        const after = [...left];
        for (const at of dropped) after[at] = "";
        if (after.every((ch) => ch === "")) return left.join("");
        left = after;
    }
}

/**
 * @param {string} s
 * @return {string[]}
 */
function allPermutations(s) {
    const used = new Array(s.length).fill(false);
    const chosen = [];
    const out = [];
    function build() {
        const position = chosen.length; // the position this call fills
        if (position === s.length) {
            const word = chosen.join("");
            out.push(word);
            return;
        }
        for (let i = 0; i < s.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.push(s[i]);
            build();
            // Taken back, so the next piece starts from the same word. Only the pictures read this variable.
            const taken = chosen.pop();
            used[i] = false;
        }
    }
    build();
    return out;
}

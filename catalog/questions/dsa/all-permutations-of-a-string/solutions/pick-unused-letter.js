/**
 * @param {string} s
 * @return {string[]}
 */
function allPermutations(s) {
    const used = new Array(s.length).fill(false);
    const chosen = [];
    const out = [];
    function build() {
        if (chosen.length === s.length) {
            out.push(chosen.join(""));
            return;
        }
        for (let i = 0; i < s.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.push(s[i]);
            build();
            chosen.pop();
            used[i] = false;
        }
    }
    build();
    return out;
}

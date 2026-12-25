/**
 * @param {number} n
 * @return {boolean}
 */
function reorderedPowerOf2(n) {
    const digits = String(n);
    const used = new Array(digits.length).fill(false);
    const arrangement = [];
    function build() {
        if (arrangement.length === digits.length) {
            if (arrangement[0] === "0") return false;
            const value = Number(arrangement.join(""));
            const rest = value & (value - 1); // value with its lowest 1 bit taken away
            return rest === 0;
        }
        for (let i = 0; i < digits.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            arrangement.push(digits[i]);
            if (build()) return true;
            arrangement.pop();
            used[i] = false;
        }
        return false;
    }
    return build();
}

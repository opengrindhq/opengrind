/**
 * @param {string} time
 * @return {string}
 */
function maximumTime(time) {
    const digits = time.split("");
    for (const place of [0, 1, 3, 4]) {
        if (digits[place] !== "?") {
            continue;
        }
        // The largest digit here that can still end up in a real time.
        let largest = 9;
        if (place === 0) {
            // A first hour digit of 2 needs a second one of 0 to 3, or one that is still hidden.
            largest = digits[1] === "?" || digits[1] <= "3" ? 2 : 1;
        } else if (place === 1) {
            largest = digits[0] === "2" ? 3 : 9;
        } else if (place === 3) {
            largest = 5;
        }
        digits[place] = String(largest);
    }
    return digits.join("");
}

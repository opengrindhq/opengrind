/**
 * @param {number} n
 * @return {number}
 */
function minSteps(n) {
    if (n === 1) return 0;
    // move names the choice being tried, so a trace of the calls can be read.
    let move = "−1";
    let rest = minSteps(n - 1);
    if (n % 2 === 0) {
        move = "÷2";
        rest = Math.min(rest, minSteps(n / 2));
    }
    if (n % 3 === 0) {
        move = "÷3";
        rest = Math.min(rest, minSteps(n / 3));
    }
    const fewest = rest + 1;
    return fewest;
}

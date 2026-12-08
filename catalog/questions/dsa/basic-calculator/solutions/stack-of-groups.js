/**
 * @param {string} s
 * @return {number}
 */
function calculate(s) {
    let result = 0, number = 0, sign = 1;
    const saved = [];  // [total, sign] of each group that is still open
    for (const c of s) {
        if (c >= "0" && c <= "9") {
            number = number * 10 + Number(c);
        } else if (c === "+" || c === "-") {
            result += sign * number;
            number = 0;
            sign = c === "+" ? 1 : -1;
        } else if (c === "(") {
            saved.push([result, sign]);
            result = 0;
            sign = 1;
        } else if (c === ")") {
            result += sign * number;
            number = 0;
            const [outerResult, outerSign] = saved.pop();
            result = outerResult + outerSign * result;
        }
    }
    return result + sign * number;
}

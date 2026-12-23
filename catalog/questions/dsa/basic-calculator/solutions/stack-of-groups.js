/**
 * @param {string} s
 * @return {number}
 */
function calculate(s) {
    let total = 0, number = 0, sign = 1;
    const saved = [];  // [total, sign] in front of each group that is still open
    for (const c of s) {
        if (c >= "0" && c <= "9") {
            number = number * 10 + Number(c);
        } else if (c === "+" || c === "-") {
            total += sign * number;
            number = 0;
            sign = c === "+" ? 1 : -1;
        } else if (c === "(") {
            saved.push([total, sign]);
            total = 0;
            sign = 1;
        } else if (c === ")") {
            const group = total + sign * number;
            number = 0;
            const [before, front] = saved.pop();
            total = before + front * group;
        }
    }
    return total + sign * number;
}

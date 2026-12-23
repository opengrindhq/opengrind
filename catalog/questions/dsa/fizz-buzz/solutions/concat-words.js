/**
 * @param {number} n
 * @return {string[]}
 */
function fizzBuzz(n) {
    const answer = [];
    for (let i = 1; i <= n; i++) {
        const rest3 = i % 3;
        const rest5 = i % 5;
        let label = "";
        if (rest3 === 0) {
            label += "Fizz";
        }
        if (rest5 === 0) {
            label += "Buzz";
        }
        answer.push(label || String(i));
    }
    return answer;
}

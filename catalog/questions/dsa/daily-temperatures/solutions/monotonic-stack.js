/**
 * @param {number[]} temperatures
 * @return {number[]}
 */
function dailyTemperatures(temperatures) {
    const n = temperatures.length;
    const answer = new Array(n).fill(0);
    const stack = [];  // days still waiting for a warmer day; the coldest is on top
    for (let i = 0; i < n; i++) {
        const t = temperatures[i];
        while (stack.length > 0 && temperatures[stack[stack.length - 1]] < t) {
            const j = stack.pop();
            const wait = i - j;
            answer[j] = wait;
        }
        stack.push(i);
    }
    return answer;
}

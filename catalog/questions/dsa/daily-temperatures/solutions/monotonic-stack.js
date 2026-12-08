/**
 * @param {number[]} temperatures
 * @return {number[]}
 */
function dailyTemperatures(temperatures) {
    const n = temperatures.length;
    const answer = new Array(n).fill(0);
    const waiting = [];  // days still waiting for a warmer day; the coldest is on top
    for (let i = 0; i < n; i++) {
        while (waiting.length > 0 && temperatures[waiting[waiting.length - 1]] < temperatures[i]) {
            const j = waiting.pop();
            answer[j] = i - j;
        }
        waiting.push(i);
    }
    return answer;
}

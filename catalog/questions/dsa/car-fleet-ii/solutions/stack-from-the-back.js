/**
 * @param {number[][]} cars
 * @return {number[]}
 */
function getCollisionTimes(cars) {
    const n = cars.length;
    const answer = new Array(n).fill(-1);
    const stack = [];
    for (let i = n - 1; i >= 0; i--) {
        const [p, s] = cars[i];
        while (stack.length > 0) {
            const j = stack[stack.length - 1];
            const [pj, sj] = cars[j];
            if (s <= sj) {
                stack.pop();
                continue;
            }
            const t = (pj - p) / (s - sj);
            if (answer[j] < 0 || t <= answer[j]) break;
            stack.pop();
        }
        if (stack.length > 0) {
            const j = stack[stack.length - 1];
            answer[i] = (cars[j][0] - p) / (s - cars[j][1]);
        }
        stack.push(i);
    }
    return answer;
}

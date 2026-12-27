/**
 * @param {number[][]} cars
 * @return {number[]}
 */
function getCollisionTimes(cars) {
    const n = cars.length;
    const answer = new Array(n).fill(-1);
    const stack = [];  // cars ahead still worth asking, nearest on top
    for (let i = n - 1; i >= 0; i--) {
        const [position, speed] = cars[i];
        while (stack.length > 0) {
            const j = stack[stack.length - 1];
            const gap = cars[j][0] - position;
            const faster = speed - cars[j][1];
            if (faster > 0) {
                const t = gap / faster;
                if (answer[j] < 0 || t <= answer[j]) {
                    answer[i] = t;
                    break;
                }
            }
            // Car i never reaches car j, or car j has joined another car by then.
            stack.pop();
        }
        stack.push(i);
    }
    return answer;
}

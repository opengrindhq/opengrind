/**
 * @param {string[][]} equations
 * @param {number[]} values
 * @param {string[][]} queries
 * @return {number[]}
 */
function calcEquation(equations, values, queries) {
    const edges = new Map();
    for (let i = 0; i < equations.length; i++) {
        const [a, b] = equations[i];
        if (!edges.has(a)) edges.set(a, new Map());
        if (!edges.has(b)) edges.set(b, new Map());
        edges.get(a).set(b, values[i]);
        edges.get(b).set(a, 1.0 / values[i]);
    }
    const answers = [];
    for (const [start, goal] of queries) {
        let answer = -1.0;
        if (edges.has(start)) {
            const stack = [[start, 1.0]];
            const seen = new Set([start]);
            while (stack.length > 0) {
                const [node, carried] = stack.pop();
                if (node === goal) {
                    answer = carried;
                    break;
                }
                for (const [next, step] of edges.get(node)) {
                    if (!seen.has(next)) {
                        seen.add(next);
                        stack.push([next, carried * step]);
                    }
                }
            }
        }
        answers.push(answer);
    }
    return answers;
}

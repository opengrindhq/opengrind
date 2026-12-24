/**
 * @param {string[][]} equations
 * @param {number[]} values
 * @param {string[][]} queries
 * @return {number[]}
 */
function calcEquation(equations, values, queries) {
    const graph = new Map();
    for (let i = 0; i < equations.length; i++) {
        const [a, b] = equations[i];
        const value = values[i];
        const inverse = 1.0 / value;
        if (!graph.has(a)) graph.set(a, new Map());
        if (!graph.has(b)) graph.set(b, new Map());
        graph.get(a).set(b, value);
        graph.get(b).set(a, inverse);
    }
    const answers = [];
    for (const [start, goal] of queries) {
        let answer = -1.0;
        if (graph.has(start)) {
            const stack = [[start, 1.0]];
            const seen = new Set([start]);
            while (stack.length > 0) {
                const [node, carried] = stack.pop();
                if (node === goal) {
                    answer = carried;
                    break;
                }
                for (const [nxt, step] of graph.get(node)) {
                    const product = carried * step;
                    if (!seen.has(nxt)) {
                        seen.add(nxt);
                        stack.push([nxt, product]);
                    }
                }
            }
        }
        answers.push(answer);
    }
    return answers;
}

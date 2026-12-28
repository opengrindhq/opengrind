/**
 * @param {number[]} queries
 * @param {number} m
 * @return {number[]}
 */
function processQueries(queries, m) {
    const order = [];
    for (let v = 1; v <= m; v++) order.push(v);
    const answers = [];
    for (const v of queries) {
        const i = order.indexOf(v);
        answers.push(i);
        order.splice(i, 1);
        order.unshift(v);
    }
    return answers;
}

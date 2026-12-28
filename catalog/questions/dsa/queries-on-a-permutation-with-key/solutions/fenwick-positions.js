/**
 * @param {number[]} queries
 * @param {number} m
 * @return {number[]}
 */
function processQueries(queries, m) {
    const q = queries.length;
    const size = m + q;
    const tree = new Array(size + 1).fill(0);
    const add = (index, delta) => {
        for (let i = index + 1; i <= size; i += i & -i) tree[i] += delta;
    };
    const countBefore = (index) => {
        let total = 0;
        for (let i = index; i > 0; i -= i & -i) total += tree[i];
        return total;
    };
    const slot = new Array(m + 1).fill(0);
    for (let v = 1; v <= m; v++) {
        slot[v] = q + v - 1;
        add(slot[v], 1);
    }
    let front = q - 1;
    const answers = [];
    for (const v of queries) {
        const s = slot[v];
        const position = countBefore(s);
        answers.push(position);
        add(s, -1);
        add(front, 1);
        slot[v] = front;
        front--;
    }
    return answers;
}

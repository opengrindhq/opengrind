/**
 * @param {number[][]} graph
 * @return {number}
 */
function catMouseGame(graph) {
    const UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;
    const n = graph.length;
    const stateIndex = (mouse, cat, turn) => (mouse * n + cat) * 2 + turn;
    const result = new Array(2 * n * n).fill(UNDECIDED);
    const movesLeft = new Array(2 * n * n).fill(0);
    for (let mouse = 0; mouse < n; mouse++) {
        for (let cat = 1; cat < n; cat++) {
            movesLeft[stateIndex(mouse, cat, 0)] = graph[mouse].length;
            movesLeft[stateIndex(mouse, cat, 1)] = graph[cat].filter((x) => x !== 0).length;
        }
    }
    const pending = [];
    for (let cat = 1; cat < n; cat++) {
        for (let turn = 0; turn < 2; turn++) {
            result[stateIndex(0, cat, turn)] = MOUSE_WINS;
            pending.push([0, cat, turn]);
        }
    }
    for (let mouse = 1; mouse < n; mouse++) {
        for (let turn = 0; turn < 2; turn++) {
            result[stateIndex(mouse, mouse, turn)] = CAT_WINS;
            pending.push([mouse, mouse, turn]);
        }
    }
    for (let head = 0; head < pending.length; head++) {
        const [mouse, cat, turn] = pending[head];
        const outcome = result[stateIndex(mouse, cat, turn)];
        if (turn === 1) {
            for (const previous of graph[mouse]) {
                const i = stateIndex(previous, cat, 0);
                if (result[i] !== UNDECIDED) continue;
                if (outcome === MOUSE_WINS) {
                    result[i] = MOUSE_WINS;
                    pending.push([previous, cat, 0]);
                } else if (--movesLeft[i] === 0) {
                    result[i] = CAT_WINS;
                    pending.push([previous, cat, 0]);
                }
            }
        } else {
            for (const previous of graph[cat]) {
                if (previous === 0) continue;
                const i = stateIndex(mouse, previous, 1);
                if (result[i] !== UNDECIDED) continue;
                if (outcome === CAT_WINS) {
                    result[i] = CAT_WINS;
                    pending.push([mouse, previous, 1]);
                } else if (--movesLeft[i] === 0) {
                    result[i] = MOUSE_WINS;
                    pending.push([mouse, previous, 1]);
                }
            }
        }
    }
    return result[stateIndex(1, 2, 0)];
}

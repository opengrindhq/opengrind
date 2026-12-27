/**
 * @param {number[][]} graph
 * @return {number}
 */
function catMouseGame(graph) {
    const UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;
    const n = graph.length;
    const grid = (valueOf) => Array.from({ length: n }, (_, mouse) => Array.from({ length: n }, (_, cat) => valueOf(mouse, cat)));
    // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
    // The chase is over once the mouse is in the hole or both share a node, whoever moves next.
    const finished = (mouse, cat) => (mouse === 0 ? MOUSE_WINS : mouse === cat ? CAT_WINS : UNDECIDED);
    const result = [grid(finished), grid(finished)];
    const pending = [];
    for (let mouse = 0; mouse < n; mouse++) {
        for (let cat = 1; cat < n; cat++) {
            if (result[0][mouse][cat] !== UNDECIDED) pending.push([mouse, cat, 0], [mouse, cat, 1]);
        }
    }
    // The cat may never enter the hole, so that neighbor is not one of its moves.
    const catMoves = graph.map((neighbors) => neighbors.filter((node) => node !== 0));
    const movesLeft = [grid((mouse, cat) => graph[mouse].length), grid((mouse, cat) => catMoves[cat].length)];

    // `pending` grows while this loop walks it, so it is a queue: first settled, first looked at.
    for (const [mouse, cat, turn] of pending) {
        const outcome = result[turn][mouse][cat];
        if (turn === 1) {
            // The mouse moved into `mouse` from `previous`, so that earlier position had the mouse to move.
            for (const previous of graph[mouse]) {
                if (result[0][previous][cat] !== UNDECIDED) continue;
                movesLeft[0][previous][cat]--;
                if (outcome === MOUSE_WINS || movesLeft[0][previous][cat] === 0) {
                    result[0][previous][cat] = outcome;
                    pending.push([previous, cat, 0]);
                }
            }
        } else {
            // The cat moved into `cat` from `previous`, so that earlier position had the cat to move.
            for (const previous of catMoves[cat]) {
                if (result[1][mouse][previous] !== UNDECIDED) continue;
                movesLeft[1][mouse][previous]--;
                if (outcome === CAT_WINS || movesLeft[1][mouse][previous] === 0) {
                    result[1][mouse][previous] = outcome;
                    pending.push([mouse, previous, 1]);
                }
            }
        }
    }
    return result[0][1][2];
}

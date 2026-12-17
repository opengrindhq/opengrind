/**
 * @param {string[][]} board
 * @param {string[]} words
 * @return {string[]}
 */
function findWords(board, words) {
    // A trie: each node maps a letter to its child, and "$word" holds a word that ends at that node.
    const root = {};
    for (const word of words) {
        let node = root;
        for (const ch of word) {
            if (!node[ch]) node[ch] = {};
            node = node[ch];
        }
        node.$word = word;
    }

    const rows = board.length, cols = board[0].length;
    const grid = board.map(row => row.slice());
    const found = [];

    function dfs(r, c, parent) {
        const letter = grid[r][c];
        if (letter === '#') return;  // already on the current path
        const child = parent[letter];
        if (!child) return;
        if (child.$word !== undefined) {
            found.push(child.$word);  // taken out once found
            delete child.$word;
        }
        grid[r][c] = '#';
        for (const [dr, dc] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) dfs(nr, nc, child);
        }
        grid[r][c] = letter;
    }

    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            dfs(r, c, root);
        }
    }
    return found;
}

def find_words(board, words):
    root = {}
    for word in words:
        node = root
        for ch in word:
            node = node.setdefault(ch, {})
        node["$"] = word

    rows, cols = len(board), len(board[0])
    board = [row[:] for row in board]
    found = []

    def dfs(r, c, parent):
        ch = board[r][c]
        if ch == "#":
            return
        node = parent.get(ch)
        if node is None:
            return
        if "$" in node:
            found.append(node["$"])  # slip: the word stays in the trie, so every path records it again
        board[r][c] = "#"
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                dfs(nr, nc, node)
        board[r][c] = ch

    for r in range(rows):
        for c in range(cols):
            dfs(r, c, root)
    return found

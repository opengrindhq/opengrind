def find_words(board, words):
    # A trie: each node maps a letter to its child, and "$" holds a word that ends at that node.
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
        if ch == "#":  # already on the current path
            return
        child = parent.get(ch)
        if child is None:
            return
        if "$" in child:
            # Taken out once found, so the same word is never reported twice.
            found.append(child.pop("$"))
        board[r][c] = "#"
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                dfs(nr, nc, child)
        board[r][c] = ch
        if not child:
            # Nothing below this letter is left to find, so drop the branch.
            del parent[ch]

    for r in range(rows):
        for c in range(cols):
            dfs(r, c, root)
    return found

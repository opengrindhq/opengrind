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
        letter = board[r][c]
        if letter == "#":  # already on the current path
            return
        child = parent.get(letter)
        if child is None:
            return
        if "$" in child:
            # Taken out once found, so the same word is never reported twice.
            found.append(child.pop("$"))
        board[r][c] = "#"
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                dfs(nr, nc, child)
        board[r][c] = letter
        spent = not child  # no word is left on this letter or after it
        if spent:
            del parent[letter]

    for r in range(rows):
        for c in range(cols):
            dfs(r, c, root)
    return found

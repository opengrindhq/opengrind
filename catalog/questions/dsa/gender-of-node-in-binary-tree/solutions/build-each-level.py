def node_gender(n: int, k: int) -> str:
    row = ["M"]
    for level in range(2, n + 1):
        built = []
        for parent in row:
            built.append(parent)  # the left child is the same
            built.append("F" if parent == "M" else "M")  # the right child is the opposite
        row = built
    return row[k - 1]

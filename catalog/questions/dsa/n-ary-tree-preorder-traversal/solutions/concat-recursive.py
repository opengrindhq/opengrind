def preorder(root):
    if root is None:
        return []
    result = [root.val]
    for child in root.children:
        part = preorder(child)
        # A join builds a new list, so everything in result is copied again.
        result = result + part
    return result

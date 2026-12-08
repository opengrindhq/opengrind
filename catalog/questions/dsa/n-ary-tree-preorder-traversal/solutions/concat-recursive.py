def preorder(root):
    if root is None:
        return []
    result = [root.val]
    for child in root.children:
        result = result + preorder(child)
    return result

def evaluate_tree(root):
    if root.left is None:
        # A leaf: its number is its answer.
        answer = root.val == 1
    else:
        left = evaluate_tree(root.left)
        right = evaluate_tree(root.right)
        if root.val == 2:
            answer = left or right
        else:
            answer = left and right
    return answer

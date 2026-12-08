def copy_of(original, cloned, target):
    if original is None:
        return None
    if original is target:
        return cloned
    return copy_of(original.left, cloned.left, target) or copy_of(original.right, cloned.right, target)

def get_target_copy(original, cloned, target):
    if original is None:
        return None
    if original is target:
        return cloned
    if original.left is not None:
        return get_target_copy(original.left, cloned.left, target)
    return get_target_copy(original.right, cloned.right, target)

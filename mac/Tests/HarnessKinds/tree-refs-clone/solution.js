function copyOf(original, cloned, target) {
    if (original === null) return null;
    if (original === target) return cloned;
    return copyOf(original.left, cloned.left, target) || copyOf(original.right, cloned.right, target);
}

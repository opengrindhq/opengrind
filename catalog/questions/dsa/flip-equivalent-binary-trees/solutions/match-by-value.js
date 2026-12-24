function flipEquiv(root1, root2) {
    // Values are unique, so a child is matched to the child with the same value. -1 stands for no child.
    const val = (node) => (node === null ? -1 : node.val);
    if (root1 === null || root2 === null) return root1 === root2;
    if (root1.val !== root2.val) return false;
    const [left1, right1] = [val(root1.left), val(root1.right)];
    const [left2, right2] = [val(root2.left), val(root2.right)];
    const straight = left1 === left2 && right1 === right2;
    const swapped = left1 === right2 && right1 === left2;
    if (straight) return flipEquiv(root1.left, root2.left) && flipEquiv(root1.right, root2.right);
    if (swapped) return flipEquiv(root1.left, root2.right) && flipEquiv(root1.right, root2.left);
    return false;
}

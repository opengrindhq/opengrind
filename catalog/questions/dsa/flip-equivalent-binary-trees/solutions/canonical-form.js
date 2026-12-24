function flipEquiv(root1, root2) {
    // A node's form is its value and the sorted forms of its two children. A missing child has the empty form.
    // Sorting the children removes every flip, so equal forms mean the trees are flip equivalent.
    const form = (node) => {
        if (node === null) return "";
        const [first, second] = [form(node.left), form(node.right)].sort();
        return `${node.val}(${first},${second})`;
    };
    return form(root1) === form(root2);
}

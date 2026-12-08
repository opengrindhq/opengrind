def build_tree(pre, leaf):
    # Wrong on purpose: the nodes after the root are split into two equal halves.
    def build(lo, hi):
        if lo >= hi:
            return None
        if leaf[lo]:
            return TreeNode(pre[lo], None, None)
        mid = (lo + 1 + hi) // 2
        return TreeNode(pre[lo], build(lo + 1, mid), build(mid, hi))

    return build(0, len(pre))

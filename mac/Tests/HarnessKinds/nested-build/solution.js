function wrap(x) {
    if (x === 0) {
        const n = new NestedInteger();
        n.setInteger(7);
        return n;
    }
    const outer = new NestedInteger();
    const inner = new NestedInteger();
    inner.add(new NestedInteger(x));
    outer.add(new NestedInteger(x));
    outer.add(inner);
    return outer;
}

class Solution {
    public NestedInteger wrap(int x) {
        if (x == 0) {
            NestedInteger n = new NestedInteger();
            n.setInteger(7);
            return n;
        }
        NestedInteger outer = new NestedInteger(), inner = new NestedInteger();
        inner.add(new NestedInteger(x));
        outer.add(new NestedInteger(x));
        outer.add(inner);
        return outer;
    }
}

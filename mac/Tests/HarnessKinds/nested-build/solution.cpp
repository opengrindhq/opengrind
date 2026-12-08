class Solution {
public:
    NestedInteger wrap(int x) {
        if (x == 0) {
            NestedInteger n;
            n.setInteger(7);
            return n;
        }
        NestedInteger outer, inner;
        inner.add(NestedInteger(x));
        outer.add(NestedInteger(x));
        outer.add(inner);
        return outer;
    }
};

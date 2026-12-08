class NestedIterator {
public:
    NestedIterator(vector<NestedInteger>& nestedList) {
        go(nestedList);
        reverse(out.begin(), out.end());
    }

    int next() {
        int v = out.back();
        out.pop_back();
        return v;
    }

    bool hasNext() {
        return !out.empty();
    }

private:
    vector<int> out;

    void go(const vector<NestedInteger>& xs) {
        for (const NestedInteger& x : xs) {
            if (x.isInteger()) out.push_back(x.getInteger());
            else go(x.getList());
        }
    }
};

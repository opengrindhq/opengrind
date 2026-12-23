class NestedIterator {
public:
    NestedIterator(vector<NestedInteger>& nestedList) : root(std::move(nestedList)) {}

    bool hasNext() { return pos < flatten().size(); }

    int next() { return flatten()[pos++]; }

private:
    vector<NestedInteger> root;
    size_t pos = 0;  // how many integers have been returned

    vector<int> flatten() const {
        vector<int> values;
        walk(root, values);
        return values;
    }

    static void walk(const vector<NestedInteger>& items, vector<int>& values) {
        for (const NestedInteger& item : items) {
            if (item.isInteger()) values.push_back(item.getInteger());
            else walk(item.getList(), values);
        }
    }
};

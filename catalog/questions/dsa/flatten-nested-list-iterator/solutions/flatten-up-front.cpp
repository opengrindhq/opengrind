class NestedIterator {
public:
    NestedIterator(vector<NestedInteger>& nestedList) {
        walk(nestedList);
        reverse(values.begin(), values.end());
    }

    bool hasNext() { return !values.empty(); }

    int next() {
        int value = values.back();
        values.pop_back();
        return value;
    }

private:
    vector<int> values;

    void walk(const vector<NestedInteger>& items) {
        for (const NestedInteger& item : items) {
            if (item.isInteger()) values.push_back(item.getInteger());
            else walk(item.getList());
        }
    }
};

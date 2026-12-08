class Solution {
public:
    int depthWeightedSum(vector<NestedInteger>& nestedList) {
        return walk(nestedList, 1);
    }

private:
    int walk(const vector<NestedInteger>& items, int depth) {
        int total = 0;
        for (const NestedInteger& item : items) {
            if (item.isInteger()) total += item.getInteger() * depth;
            else total += walk(item.getList(), depth + 1);
        }
        return total;
    }
};

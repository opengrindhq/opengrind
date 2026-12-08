class Solution {
public:
    int depthSum(vector<NestedInteger>& items) {
        return total(items, 1);
    }

private:
    int total(const vector<NestedInteger>& xs, int d) {
        int sum = 0;
        for (const NestedInteger& x : xs) sum += x.isInteger() ? x.getInteger() * d : total(x.getList(), d + 1);
        return sum;
    }
};

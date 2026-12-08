class Solution {
public:
    int inverseWeightSum(vector<NestedInteger>& nestedList) {
        int unweighted = 0;
        int total = 0;
        vector<const NestedInteger*> level;
        for (const NestedInteger& item : nestedList) level.push_back(&item);
        while (!level.empty()) {
            vector<const NestedInteger*> below;
            for (const NestedInteger* item : level) {
                if (item->isInteger()) {
                    unweighted += item->getInteger();
                } else {
                    for (const NestedInteger& sub : item->getList()) below.push_back(&sub);
                }
            }
            total += unweighted;
            level = below;
        }
        return total;
    }
};

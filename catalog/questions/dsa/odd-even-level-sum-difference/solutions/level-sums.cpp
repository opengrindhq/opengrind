#include <vector>
using namespace std;

class Solution {
public:
    int oddEvenLevelSumDifference(vector<int>& values) {
        int n = values.size();
        if (values[0] == -1) return 0;
        long long oddSum = 0, evenSum = 0;
        vector<int> level{values[0]};
        int nextSlot = 1, depth = 1;
        while (!level.empty()) {
            long long levelSum = 0;
            for (int v : level) levelSum += v;
            if (depth % 2 == 1) oddSum += levelSum; else evenSum += levelSum;
            vector<int> children;
            for (size_t i = 0; i < level.size(); i++) {
                for (int k = 0; k < 2; k++) {
                    int v = nextSlot < n ? values[nextSlot] : -1;
                    nextSlot++;
                    if (v != -1) children.push_back(v);
                }
            }
            level = children;
            depth++;
        }
        long long diff = oddSum - evenSum;
        return (int)(diff < 0 ? -diff : diff);
    }
};

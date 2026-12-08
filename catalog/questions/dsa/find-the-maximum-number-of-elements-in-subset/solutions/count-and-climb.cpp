#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(vector<int>& nums) {
        unordered_map<long long, int> count;
        for (int v : nums) count[v]++;
        int best = 0;
        if (count.count(1)) {
            int ones = count[1];
            best = ones % 2 ? ones : ones - 1;
        }
        for (auto& entry : count) {
            long long base = entry.first;
            if (base == 1) continue;
            int length = 0;
            long long top = base;
            while (count.count(top) && count[top] >= 2) {
                length += 2;
                top *= top;
            }
            length += (count.count(top) && count[top] == 1) ? 1 : -1;
            best = max(best, length);
        }
        return best;
    }
};

#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int totalFruit(vector<int>& fruits) {
        unordered_map<int, int> counts;
        int left = 0;
        int best = 0;
        for (int right = 0; right < (int)fruits.size(); ++right) {
            int kind = fruits[right];
            ++counts[kind];
            while (counts.size() > 2) {
                int gone = fruits[left];
                if (--counts[gone] == 0) {
                    counts.erase(gone);
                }
                ++left;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};

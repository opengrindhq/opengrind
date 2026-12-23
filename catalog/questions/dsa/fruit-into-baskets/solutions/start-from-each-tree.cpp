#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int totalFruit(vector<int>& fruits) {
        int n = (int)fruits.size();
        int best = 0;
        for (int start = 0; start < n; ++start) {
            unordered_set<int> kinds;
            for (int right = start; right < n; ++right) {
                kinds.insert(fruits[right]);
                if (kinds.size() > 2) {
                    break;
                }
                int length = right - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};

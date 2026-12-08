#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConsistentSegment(vector<int>& arr) {
        unordered_map<int, int> counts;
        int left = 0, most = 0, best = 0;
        for (int right = 0; right < (int)arr.size(); right++) {
            most = max(most, ++counts[arr[right]]);
            if (right - left + 1 - most > 1) {
                counts[arr[left]]--;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};

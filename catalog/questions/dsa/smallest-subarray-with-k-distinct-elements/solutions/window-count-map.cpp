#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestKDistinctWindow(vector<int>& values, int k) {
        unordered_map<int, int> counts;
        int left = 0;
        vector<int> best;
        for (int right = 0; right < (int)values.size(); right++) {
            counts[values[right]]++;
            while ((int)counts.size() > k) {
                if (--counts[values[left]] == 0) counts.erase(values[left]);
                left++;
            }
            if ((int)counts.size() == k) {
                while (counts[values[left]] > 1) {
                    counts[values[left]]--;
                    left++;
                }
                if (best.empty() || right - left < best[1] - best[0]) best = {left, right};
            }
        }
        return best.empty() ? vector<int>{-1, -1} : best;
    }
};

#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minGroupsForValidAssignment(vector<int>& balls) {
        unordered_map<int, int> seen;
        for (int ball : balls) {
            seen[ball]++;
        }
        vector<int> counts;
        for (auto& entry : seen) {
            counts.push_back(entry.second);
        }
        int smallest = *min_element(counts.begin(), counts.end());
        int best = balls.size();
        for (int size = 1; size <= smallest; size++) {
            int total = 0;
            bool fits = true;
            for (int count : counts) {
                int boxes = (count + size) / (size + 1);
                if (boxes * size > count) {
                    fits = false;
                    break;
                }
                total += boxes;
            }
            if (fits) {
                best = min(best, total);
            }
        }
        return best;
    }
};

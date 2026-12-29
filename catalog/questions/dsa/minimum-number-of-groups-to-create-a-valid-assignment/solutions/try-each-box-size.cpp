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
            int most = size + 1;
            int total = 0;
            bool fits = true;
            for (int count : counts) {
                int boxes = (count + size) / most;
                total += boxes;
                int spare = count - boxes * size;
                if (spare < 0) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                best = min(best, total);
            }
        }
        return best;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(vector<int>& nums) {
        vector<pair<int, int>> runs;  // each open run as {last value, length}
        for (int x : nums) {
            int need = x - 1;
            vector<int> takers;
            for (int i = 0; i < (int)runs.size(); i++) {
                if (runs[i].first == need) takers.push_back(i);
            }
            if (!takers.empty()) {
                int pick = takers[0];
                for (int i : takers) {
                    if (runs[i].second < runs[pick].second) pick = i;  // the shortest run that can take x
                }
                runs[pick].first = x;
                runs[pick].second++;
            } else {
                runs.push_back({x, 1});
            }
        }
        for (auto& run : runs) {
            if (run.second < 3) return false;
        }
        return true;
    }
};

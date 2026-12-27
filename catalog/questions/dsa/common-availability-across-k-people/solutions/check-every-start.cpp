#include <vector>
using namespace std;

class Solution {
public:
    bool commonFreeTime(vector<vector<int>>& people) {
        int k = people.size();
        vector<int> starts;
        for (auto& flat : people)
            for (size_t i = 0; i < flat.size(); i += 2) starts.push_back(flat[i]);
        for (int moment : starts) {
            int free = 0;
            for (auto& flat : people) {
                for (size_t i = 0; i < flat.size(); i += 2) {
                    if (flat[i] <= moment && moment <= flat[i + 1]) {
                        // One stretch is enough: a person counts once.
                        free++;
                        break;
                    }
                }
            }
            if (free == k) return true;
        }
        return false;
    }
};

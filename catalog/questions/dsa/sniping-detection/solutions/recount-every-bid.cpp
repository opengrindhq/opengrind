#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> snipingDetection(vector<int>& user_ids, vector<int>& timestamps, int k, int w) {
        vector<vector<int>> out;
        for (int i = 0; i < (int)user_ids.size(); i++) {
            int uid = user_ids[i], t = timestamps[i];
            unordered_map<int, int> counts;  // user -> their bids that count now
            int oldest = i + 1;
            while (oldest > 0 && t - timestamps[oldest - 1] < w) {
                oldest--;
                counts[user_ids[oldest]]++;
            }
            int smallest = -1;
            for (auto& [user, count] : counts) {
                if (count >= k && (smallest == -1 || user < smallest)) smallest = user;
            }
            int qualifies = counts[uid] >= k ? 1 : 0;
            out.push_back({qualifies, smallest});
        }
        return out;
    }
};

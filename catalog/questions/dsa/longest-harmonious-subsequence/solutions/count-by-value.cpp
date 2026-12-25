#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findLHS(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            int copies = counts[x] + 1;
            counts[x] = copies;
        }
        int best = 0;
        for (auto& [value, copies] : counts) {
            int partner = value + 1;
            int length = 0;
            if (counts.count(partner)) {
                int partnerCopies = counts[partner];
                length = copies + partnerCopies;
            }
            best = max(best, length);
        }
        return best;
    }
};

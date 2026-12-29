#include <algorithm>
#include <map>
#include <vector>
using namespace std;

struct Option {
    int value;
    int count;    // how many the group holds
    int changes;  // changes to make the whole group that value
};

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int n = nums.size();
        vector<Option> groups[2];
        for (int p = 0; p < 2; p++) {
            map<int, int> counts;
            int size = 0;
            for (int i = p; i < n; i += 2) {
                counts[nums[i]]++;
                size++;
            }
            for (map<int, int>::iterator it = counts.begin(); it != counts.end(); ++it) {
                Option option = {it->first, it->second, size - it->second};
                groups[p].push_back(option);
            }
            if (groups[p].size() < 2) {
                Option fresh = {-1, 0, size};  // a new value: -1 is never in the array
                groups[p].push_back(fresh);
            }
        }
        int result = n;
        for (size_t a = 0; a < groups[0].size(); a++) {
            for (size_t b = 0; b < groups[1].size(); b++) {
                int changes = groups[0][a].changes + groups[1][b].changes;
                if (groups[0][a].value != groups[1][b].value) result = min(result, changes);
            }
        }
        return result;
    }
};

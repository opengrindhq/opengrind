#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> busiestPoints(vector<int>& entries, vector<int>& exits) {
        int size = *max_element(exits.begin(), exits.end()) + 2;
        vector<int> diff(size, 0);
        for (size_t i = 0; i < entries.size(); i++) {
            diff[entries[i]]++;
            diff[exits[i] + 1]--;
        }
        int best = -1, count = 0;
        vector<int> result;
        for (int t = 0; t < size - 1; t++) {
            count += diff[t];
            if (count > best) {
                best = count;
                result.clear();
                result.push_back(t);
            } else if (count == best) {
                result.push_back(t);
            }
        }
        return result;
    }
};

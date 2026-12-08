#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumRemovals(string s, string p, vector<int>& removable) {
        int low = 0, high = (int)removable.size();
        while (low < high) {
            int mid = (low + high + 1) / 2;
            vector<char> gone(s.size(), 0);
            for (int i = 0; i < mid; i++) gone[removable[i]] = 1;
            size_t j = 0;
            for (size_t idx = 0; idx < s.size() && j < p.size(); idx++) {
                if (!gone[idx] && s[idx] == p[j]) j++;
            }
            if (j == p.size()) low = mid;
            else high = mid - 1;
        }
        return low;
    }
};

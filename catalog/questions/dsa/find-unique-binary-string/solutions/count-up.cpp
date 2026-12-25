#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string findDifferentBinaryString(vector<string>& nums) {
        int n = nums.size();
        unordered_set<string> taken(nums.begin(), nums.end());
        // Only n strings are taken, so one of these n + 1 candidates is free.
        for (int value = 0; value <= n; value++) {
            string candidate;
            for (int place = n - 1; place >= 0; place--) {
                candidate += (value >> place) & 1 ? '1' : '0';
            }
            if (!taken.count(candidate)) return candidate;
        }
        return "";  // never reached
    }
};

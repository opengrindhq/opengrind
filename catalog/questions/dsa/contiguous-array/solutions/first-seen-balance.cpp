#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxLength(vector<int>& nums) {
        unordered_map<int, int> firstSeen;
        firstSeen[0] = -1; // total 0 comes before the list
        int balance = 0;
        int best = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            balance += nums[i] == 1 ? 1 : -1;
            int length = 0;
            auto it = firstSeen.find(balance);
            if (it != firstSeen.end()) {
                int before = it->second;
                length = i - before; // the values after before, up to i, cancel out
            } else {
                firstSeen[balance] = i; // only the first position, never a later one
            }
            best = max(best, length);
        }
        return best;
    }
};

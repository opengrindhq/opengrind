#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxLength(vector<int>& nums) {
        unordered_map<int, int> firstSeen;
        firstSeen[0] = -1;
        int balance = 0;
        int best = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            balance += nums[i] == 1 ? 1 : -1;
            auto it = firstSeen.find(balance);
            if (it != firstSeen.end()) {
                best = max(best, i - it->second);
            } else {
                firstSeen[balance] = i;
            }
        }
        return best;
    }
};

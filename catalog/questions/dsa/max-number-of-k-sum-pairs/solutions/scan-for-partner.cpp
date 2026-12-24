#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums, int k) {
        vector<int> remaining = nums;
        int operations = 0;
        bool found = true;
        while (found) {
            found = false;
            for (int i = 0; i < (int)remaining.size() && !found; i++) {
                int first = remaining[i];
                for (int j = i + 1; j < (int)remaining.size(); j++) {
                    int second = remaining[j];
                    if (first + second == k) {
                        // Remove the later index first, so the earlier one keeps its place.
                        remaining.erase(remaining.begin() + j);
                        remaining.erase(remaining.begin() + i);
                        operations++;
                        found = true;
                        break;
                    }
                }
            }
        }
        return operations;
    }
};

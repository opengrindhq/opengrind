#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums) {
        int n = nums.size();
        // options[k] is the number itself (no swap) plus every value one digit swap can make.
        vector<unordered_set<int>> options(n);
        for (int k = 0; k < n; k++) {
            options[k].insert(nums[k]);
        }
        for (int k = 0; k < n; k++) {
            string digits = to_string(nums[k]);
            int d = digits.size();
            for (int a = 0; a < d - 1; a++) {
                for (int b = a + 1; b < d; b++) {
                    string swapped = digits;
                    swap(swapped[a], swapped[b]);
                    int value = stoi(swapped);
                    options[k].insert(value);
                }
            }
        }

        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int x = nums[i];
                int y = nums[j];
                const unordered_set<int>& fromX = options[i];
                const unordered_set<int>& fromY = options[j];
                // One swap on either side is enough; a swap on both sides is not allowed.
                if (fromX.count(y) || fromY.count(x)) {
                    count++;
                }
            }
        }
        return count;
    }
};

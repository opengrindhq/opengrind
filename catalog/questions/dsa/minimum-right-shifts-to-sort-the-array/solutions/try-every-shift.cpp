#include <vector>
using namespace std;

class Solution {
public:
    int minimumRightShifts(vector<int>& nums) {
        int n = (int)nums.size();
        for (int shifts = 0; shifts < n; shifts++) {
            // After this many right shifts, the value from position start is at the front.
            int start = (n - shifts) % n;
            vector<int> row(nums.begin() + start, nums.end());
            row.insert(row.end(), nums.begin(), nums.begin() + start);
            bool inOrder = true;
            for (int i = 0; i < n - 1; i++) {
                int value = row[i];
                int after = row[i + 1];
                if (value > after) {
                    inOrder = false;
                    break;
                }
            }
            if (inOrder) {
                return shifts;
            }
        }
        return -1;
    }
};

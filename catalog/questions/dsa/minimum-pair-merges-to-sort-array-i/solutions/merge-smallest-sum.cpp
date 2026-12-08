#include <vector>
using namespace std;

class Solution {
public:
    int minimumPairMerges(vector<int>& nums) {
        vector<int> a = nums;
        int steps = 0;
        while (true) {
            bool sorted = true;
            int best = -1;  // leftmost pair with the smallest sum
            for (int i = 0; i + 1 < (int)a.size(); i++) {
                if (a[i] > a[i + 1]) {
                    sorted = false;
                }
                if (best == -1 || a[i] + a[i + 1] < a[best] + a[best + 1]) {
                    best = i;
                }
            }
            if (sorted) {
                return steps;
            }
            a[best] += a[best + 1];
            a.erase(a.begin() + best + 1);
            steps++;
        }
    }
};

#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequencyElements(vector<int>& nums) {
        vector<int> counts;
        for (int v : nums) {
            // Scan the whole list again to count the copies of v.
            int c = 0;
            for (int x : nums) {
                if (x == v) c++;
            }
            counts.push_back(c);
        }
        int top = *max_element(counts.begin(), counts.end());
        int total = 0;
        for (int c : counts) {
            if (c == top) total++;
        }
        return total;
    }
};

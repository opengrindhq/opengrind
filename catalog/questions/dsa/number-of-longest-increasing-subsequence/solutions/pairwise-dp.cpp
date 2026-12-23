#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countLongestIncreasing(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> length(n, 1);  // the longest rising run that ends at each position
        // How many runs of that length end there. Unsigned: a count the answer never uses may wrap around.
        vector<unsigned long long> ways(n, 1);
        for (int i = 0; i < n; i++) {
            vector<int> before;  // positions that can come just before i in a longest run ending at i
            for (int j = 0; j < i; j++) {
                if (nums[j] < nums[i]) {
                    if (length[j] + 1 > length[i]) {
                        length[i] = length[j] + 1;
                        before = {j};
                    } else if (length[j] + 1 == length[i]) {
                        before.push_back(j);
                    }
                }
            }
            if (!before.empty()) {
                ways[i] = 0;
                for (int j : before) ways[i] += ways[j];
            }
        }
        int best = *max_element(length.begin(), length.end());
        unsigned long long total = 0;
        for (int i = 0; i < n; i++) {
            if (length[i] == best) total += ways[i];
        }
        return (int)total;
    }
};

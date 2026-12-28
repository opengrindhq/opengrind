#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> handleQuery(vector<int>& nums1, vector<int>& nums2, vector<vector<int>>& queries) {
        vector<int> bits = nums1;
        int ones = 0;
        for (int bit : bits) ones += bit;
        long long total = 0;
        for (int x : nums2) total += x;
        vector<long long> answers;
        for (auto& q : queries) {
            if (q[0] == 1) {
                for (int i = q[1]; i <= q[2]; i++) {
                    if (bits[i]) {
                        ones--;
                    } else {
                        ones++;
                    }
                    bits[i] ^= 1;
                }
            } else if (q[0] == 2) {
                long long growth = (long long)q[1] * ones;
                total += growth;
            } else {
                answers.push_back(total);
            }
        }
        return answers;
    }
};

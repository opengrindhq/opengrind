#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string divideIntoIncreasing(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        int most = 0;
        long long need = 0;
        for (int x : nums) {
            int c = ++counts[x];
            if (c > most) {
                most = c;                   // one more copy, one more subsequence
                need = (long long)most * k;  // and k more places to fill
            }
        }
        return need <= (long long)nums.size() ? "YES" : "NO";
    }
};

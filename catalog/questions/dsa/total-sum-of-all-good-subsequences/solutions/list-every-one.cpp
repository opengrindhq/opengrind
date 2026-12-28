#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfGoodSubsequences(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> good;  // every good subsequence so far
        long long answer = 0;
        for (int x : nums) {
            // x can follow only a subsequence whose last number is one away from it.
            vector<vector<int>> made = {{x}};
            for (const vector<int>& seq : good) {
                if (abs(seq.back() - x) == 1) {
                    made.push_back(seq);
                    made.back().push_back(x);
                }
            }
            long long added = 0;
            for (const vector<int>& seq : made) {
                for (int value : seq) added += value;
            }
            good.insert(good.end(), made.begin(), made.end());
            answer = (answer + added) % MOD;
        }
        return (int)answer;
    }
};

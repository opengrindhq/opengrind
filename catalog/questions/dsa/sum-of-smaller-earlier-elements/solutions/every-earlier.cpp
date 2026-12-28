#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumSmallerEarlier(vector<int>& resistance) {
        const long long MOD = 1'000'000'007LL;
        vector<int> result;
        for (int i = 0; i < (int)resistance.size(); i++) {
            int x = resistance[i];
            long long total = 0;
            for (int j = 0; j < i; j++) {
                if (resistance[j] < x) total += resistance[j];
            }
            result.push_back((int)(total % MOD));
        }
        return result;
    }
};

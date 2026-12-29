#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countAnagramPhrases(vector<string>& words, vector<vector<string>>& phrases) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (vector<string>& phrase : phrases) {
            long long ways = 1;
            for (string target : phrase) {
                sort(target.begin(), target.end());
                long long choices = 0;
                for (string x : words) {
                    sort(x.begin(), x.end());
                    if (x == target) choices++;
                }
                ways = ways * choices % MOD;
            }
            total = (total + ways) % MOD;
        }
        return (int)total;
    }
};

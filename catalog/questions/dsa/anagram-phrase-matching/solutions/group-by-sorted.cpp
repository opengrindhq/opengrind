#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countAnagramPhrases(vector<string>& words, vector<vector<string>>& phrases) {
        const long long MOD = 1000000007LL;
        unordered_map<string, long long> counts;
        for (string key : words) {
            sort(key.begin(), key.end());
            counts[key]++;
        }
        long long total = 0;
        for (vector<string>& phrase : phrases) {
            long long ways = 1;
            for (string wanted : phrase) {
                sort(wanted.begin(), wanted.end());
                auto it = counts.find(wanted);
                long long choices = (it == counts.end()) ? 0 : it->second;
                ways = ways * choices % MOD;
            }
            total = (total + ways) % MOD;
        }
        return (int)total;
    }
};

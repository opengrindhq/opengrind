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
        for (string w : words) {
            sort(w.begin(), w.end());
            counts[w]++;
        }
        long long total = 0;
        for (vector<string>& phrase : phrases) {
            long long ways = 1;
            for (string w : phrase) {
                sort(w.begin(), w.end());
                auto it = counts.find(w);
                long long c = (it == counts.end()) ? 0 : it->second;
                ways = ways * c % MOD;
            }
            total = (total + ways) % MOD;
        }
        return (int)total;
    }
};

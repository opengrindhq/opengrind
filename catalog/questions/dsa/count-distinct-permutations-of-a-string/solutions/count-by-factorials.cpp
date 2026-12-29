#include <map>
#include <string>
using namespace std;

class Solution {
public:
    long long countDistinctPermutations(string s) {
        int n = s.size();
        map<char, int> counts;
        for (char c : s) counts[c]++;
        long long result = 1;
        for (int i = 2; i <= n; i++) result *= i;
        for (auto &p : counts) {
            int k = p.second;
            long long repeats = 1;  // the ways the k copies of this letter can trade places
            for (int i = 2; i <= k; i++) repeats *= i;
            result /= repeats;
        }
        return result;
    }
};

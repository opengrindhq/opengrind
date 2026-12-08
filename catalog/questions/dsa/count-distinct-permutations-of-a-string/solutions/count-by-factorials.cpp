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
            for (int i = 2; i <= p.second; i++) result /= i;
        }
        return result;
    }
};

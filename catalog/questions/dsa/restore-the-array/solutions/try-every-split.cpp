#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    int numberOfArrays(string s, int k) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        vector<long long> ways(n + 1, 0);  // ways[i]: how many lists print the first i digits
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            long long total = 0;
            for (int start = 0; start < end; start++) {
                if (s[start] == '0' || end - start > (int)to_string(k).size()) continue;
                long long piece = stoll(s.substr(start, end - start));  // the last number of the list
                if (piece <= k) {
                    total = (total + ways[start]) % MOD;
                }
            }
            ways[end] = total;
        }
        return (int)ways[n];
    }
};

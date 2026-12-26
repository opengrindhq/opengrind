#include <algorithm>
#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    int numberOfArrays(string s, int k) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // A number with more digits than k is bigger than k, so no piece is longer than this.
        int longest = to_string(k).size();
        vector<long long> ways(n + 1, 0);  // ways[i]: how many lists print the first i digits
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            for (int length = 1; length <= min(longest, end); length++) {
                int start = end - length;
                if (s[start] == '0') continue;
                long long piece = stoll(s.substr(start, length));  // the last number of the list
                if (piece > k) continue;
                ways[end] = (ways[end] + ways[start]) % MOD;
            }
        }
        return (int)ways[n];
    }
};

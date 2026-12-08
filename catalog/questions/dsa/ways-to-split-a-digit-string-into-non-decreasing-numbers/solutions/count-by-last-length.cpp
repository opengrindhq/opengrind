#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfCombinations(string num) {
        const long long MOD = 1000000007LL;
        int n = (int)num.size();
        // upto[end][len]: the splits of num[0..end) whose last number has at most len digits.
        vector<vector<long long>> upto(n + 1);
        upto[0] = {0};
        for (int end = 1; end <= n; end++) {
            vector<long long> row(end + 1, 0);
            long long total = 0;
            for (int len = 1; len <= end; len++) {
                int start = end - len;
                long long ways = 0;
                if (num[start] != '0') {
                    if (start == 0) {
                        ways = 1;
                    } else if (len > start) {
                        ways = upto[start][start];
                    } else {
                        const vector<long long>& prev = upto[start];
                        ways = prev[len - 1];
                        long long same = ((prev[len] - ways) % MOD + MOD) % MOD;
                        if (same != 0 && num.compare(start - len, len, num, start, len) <= 0) {
                            ways += same;
                        }
                    }
                }
                total += ways;
                row[len] = total % MOD;
            }
            upto[end] = row;
        }
        return (int)upto[n][n];
    }
};

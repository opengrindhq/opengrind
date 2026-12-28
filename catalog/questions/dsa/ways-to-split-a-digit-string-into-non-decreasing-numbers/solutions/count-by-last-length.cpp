#include <string>
#include <string_view>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfCombinations(string num) {
        const long long MOD = 1000000007LL;
        int n = (int)num.size();
        string_view text(num);
        // upto[end][length]: the splits of num[0..end) whose last number has at most length digits.
        vector<vector<long long>> upto(n + 1);
        upto[0] = {0};
        for (int end = 1; end <= n; end++) {
            vector<long long> row(end + 1, 0);
            long long total = 0;
            for (int length = 1; length <= end; length++) {
                int start = end - length;
                long long ways = 0;
                if (num[start] != '0') {
                    string_view last = text.substr(start, length);
                    if (start == 0) {
                        ways = 1;
                    } else {
                        const vector<long long>& prev = upto[start];
                        if (length > start) {
                            // Every number before this one is shorter, so every split of that text counts.
                            ways = prev[start];
                        } else {
                            // Shorter numbers before it always count. The one of the same length counts if it is not larger.
                            long long shorter = prev[length - 1];
                            long long same = ((prev[length] - shorter) % MOD + MOD) % MOD;
                            ways = shorter;
                            if (same != 0) {
                                string_view before = text.substr(start - length, length);
                                if (before <= last) {
                                    ways += same;
                                }
                            }
                        }
                    }
                }
                total += ways;
                row[length] = total % MOD;
            }
            upto[end] = row;
        }
        return (int)upto[n][n];
    }
};

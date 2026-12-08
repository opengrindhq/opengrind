#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string nthNumber(int n) {
        long long m = n;
        vector<vector<long long>> ways(40, vector<long long>(11, 0));
        ways[0][0] = 1;
        for (int k = 1; k < 40; k++)
            for (int s = 0; s <= 10; s++)
                for (int d = 0; d <= 9 && d <= s; d++)
                    ways[k][s] += ways[k - 1][s - d];
        int length = 1;
        while (true) {
            long long count = 0;
            for (int d = 1; d <= 9; d++) count += ways[length - 1][10 - d];
            if (m <= count) break;
            m -= count;
            length++;
        }
        string digits;
        int rem = 10;
        for (int pos = 0; pos < length; pos++) {
            int left = length - pos - 1;
            int start = pos == 0 ? 1 : 0;
            for (int d = start; d <= 9 && d <= rem; d++) {
                long long c = ways[left][rem - d];
                if (m <= c) {
                    digits += char('0' + d);
                    rem -= d;
                    break;
                }
                m -= c;
            }
        }
        return digits;
    }
};

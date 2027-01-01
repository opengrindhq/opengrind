#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(long long x) {
        if (x < 2) return false;
        if (x % 2 == 0) return x == 2;
        for (long long d = 3; d * d <= x; d += 2) {
            if (x % d == 0) return false;
        }
        return true;
    }

    int countPrimeSplits(string s) {
        int n = s.size();
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                string piece = s.substr(start, end - start);  // the last piece, if the cut before it is at start
                bool prime = s[start] != '0' && isPrime(stoll(piece));
                if (prime) {
                    ways[end] += ways[start];
                }
            }
        }
        return (int)ways[n];
    }
};

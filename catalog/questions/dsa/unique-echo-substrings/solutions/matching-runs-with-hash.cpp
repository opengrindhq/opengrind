#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctEchoSubstrings(string text) {
        const long long M1 = 67108859LL, M2 = 33554393LL, B = 131;
        int n = text.size();
        vector<long long> h1(n + 1, 0), h2(n + 1, 0), p1(n + 1, 1), p2(n + 1, 1);
        for (int k = 0; k < n; k++) {
            long long code = (unsigned char)text[k];
            h1[k + 1] = (h1[k] * B + code) % M1;
            h2[k + 1] = (h2[k] * B + code) % M2;
            p1[k + 1] = p1[k] * B % M1;
            p2[k + 1] = p2[k] * B % M2;
        }
        unordered_set<long long> seen;
        for (int half = 1; half <= n / 2; half++) {
            int run = 0;
            for (int j = 0; j + half < n; j++) {
                if (text[j] == text[j + half]) {
                    run++;
                    if (run >= half) {
                        int start = j - half + 1, end = start + 2 * half;
                        long long a = ((h1[end] - h1[start] * p1[2 * half]) % M1 + M1) % M1;
                        long long b = ((h2[end] - h2[start] * p2[2 * half]) % M2 + M2) % M2;
                        seen.insert(a * M2 + b);
                    }
                } else {
                    run = 0;
                }
            }
        }
        return (int)seen.size();
    }
};

#include <algorithm>
#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generateBinaryNumbers(int n) {
        vector<string> result;
        queue<long long> q;
        q.push(1);
        while (!q.empty()) {
            long long x = q.front();
            q.pop();
            if (x > n) break;
            string bits;
            for (long long v = x; v > 0; v /= 2) bits.push_back(char('0' + v % 2));
            reverse(bits.begin(), bits.end());
            result.push_back(bits);
            q.push(2 * x);
            q.push(2 * x + 1);
        }
        return result;
    }
};

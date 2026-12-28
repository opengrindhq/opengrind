#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestPrefixWithKPrimes(vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& q : queries) {
            int a = q[0], b = q[1], k = q[2];
            int answer = -1;
            int found = 0;
            for (int x = a; x <= b; x++) {
                int divisor = smallestDivisor(x);  // x itself when nothing smaller divides it
                if (x > 1 && divisor == x) found++;
                if (found == k) {
                    answer = x;
                    break;
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }

private:
    int smallestDivisor(int x) {
        for (int d = 2; d * d <= x; d++)
            if (x % d == 0) return d;
        return x;
    }
};

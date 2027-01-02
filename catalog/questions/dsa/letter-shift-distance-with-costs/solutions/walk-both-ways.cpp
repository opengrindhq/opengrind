#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long shiftDistance(string s, string t, vector<int>& nextCost, vector<int>& previousCost) {
        long long total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            int a = s[i] - 'a';
            int b = t[i] - 'a';
            int ahead = (b - a + 26) % 26;  // shifts needed going forward
            int back = (a - b + 26) % 26;   // shifts needed going backward
            long long forward = 0;
            for (int step = 0; step < ahead; step++) {
                int up = (a + step) % 26;  // the letter this shift leaves
                forward += nextCost[up];
            }
            long long backward = 0;
            for (int step = 0; step < back; step++) {
                int down = (a - step + 26) % 26;
                backward += previousCost[down];
            }
            long long cheaper = min(forward, backward);
            total += cheaper;
        }
        return total;
    }
};

#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumOperations(string num) {
        int n = (int)num.size();
        int best = n;  // delete every digit: nothing is left, which reads as 0
        if (num.find('0') != string::npos) {
            best = n - 1;  // keep a single 0
        }
        const char endings[4][2] = {{'0', '0'}, {'2', '5'}, {'5', '0'}, {'7', '5'}};
        for (auto &e : endings) {
            int tail = (int)num.rfind(e[1]);
            if (tail <= 0) continue;
            int head = (int)num.rfind(e[0], tail - 1);
            if (head < 0) continue;
            best = min(best, n - 2 - head);
        }
        return best;
    }
};

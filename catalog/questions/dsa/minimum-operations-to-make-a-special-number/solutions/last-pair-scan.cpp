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
        const string endings[] = {"00", "25", "50", "75"};
        for (const string& pair : endings) {
            int tail = (int)num.rfind(pair[1]);  // -1 when the digit is missing
            if (tail <= 0) continue;
            int head = (int)num.rfind(pair[0], tail - 1);
            if (head == -1) continue;
            // Keep everything before head, then the pair itself.
            int cost = n - 2 - head;
            best = min(best, cost);
        }
        return best;
    }
};

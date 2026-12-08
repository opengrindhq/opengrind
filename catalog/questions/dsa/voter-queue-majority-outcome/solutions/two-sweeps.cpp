#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string electionOutcome(string queue) {
        int n = queue.size();
        int far = 2 * n + 5;
        vector<int> distB(n, far), distA(n, far);
        int lastB = -1;
        for (int i = 0; i < n; i++) {
            if (queue[i] == 'B') lastB = i;
            if (lastB >= 0) distB[i] = i - lastB;
        }
        int nextA = -1;
        for (int i = n - 1; i >= 0; i--) {
            if (queue[i] == 'A') nextA = i;
            if (nextA >= 0) distA[i] = nextA - i;
        }
        int a = 0, b = 0;
        for (int i = 0; i < n; i++) {
            char c = queue[i];
            if (c == 'A') a++;
            else if (c == 'B') b++;
            else if (distA[i] < distB[i]) a++;
            else if (distB[i] < distA[i]) b++;
        }
        if (a > b) return "A";
        if (b > a) return "B";
        return "TIE";
    }
};

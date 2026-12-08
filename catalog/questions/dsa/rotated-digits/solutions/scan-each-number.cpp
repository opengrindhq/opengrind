using namespace std;

class Solution {
public:
    int rotatedDigits(int n) {
        int count = 0;
        for (int x = 1; x <= n; x++) {
            bool valid = true, changed = false;
            for (int v = x; v > 0; v /= 10) {
                int d = v % 10;
                if (d == 3 || d == 4 || d == 7) {
                    valid = false;
                    break;
                }
                if (d == 2 || d == 5 || d == 6 || d == 9) changed = true;
            }
            if (valid && changed) count++;
        }
        return count;
    }
};

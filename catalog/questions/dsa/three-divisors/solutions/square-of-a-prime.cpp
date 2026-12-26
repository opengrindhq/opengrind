using namespace std;

class Solution {
public:
    bool isThree(int n) {
        int root = 0;
        while ((root + 1) * (root + 1) <= n) {
            root++;
        }
        if (root * root != n || root < 2) return false;
        for (int d = 2; d < root; d++) {
            int remainder = root % d;
            if (remainder == 0) return false;
        }
        return true;
    }
};

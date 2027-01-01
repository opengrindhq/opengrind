using namespace std;

class Solution {
public:
    int distinctIntegers(int n) {
        int count = 1;
        int x = n;
        while (x > 2) {
            int below = x - 1;  // x % below is 1, so x writes below
            count += 1;
            x = below;
        }
        return count;
    }
};

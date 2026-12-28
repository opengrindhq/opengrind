using namespace std;

class Solution {
public:
    long long flowerGame(int n, int m) {
        // Ana takes the last flower exactly when x + y is odd: odd x with even y, or even x with odd y.
        long long oddX = (n + 1) / 2, evenX = n / 2;
        long long oddY = (m + 1) / 2, evenY = m / 2;
        return oddX * evenY + evenX * oddY;
    }
};

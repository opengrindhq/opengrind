using namespace std;

class Solution {
public:
    bool threeConsecutiveOdds(vector<int>& arr) {
        int run = 0;
        for (int x : arr) {
            if (x % 2 != 0) {
                run++;
                if (run == 3) return true;
            } else {
                run = 0;
            }
        }
        return false;
    }
};

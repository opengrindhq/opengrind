#include <vector>
#include <algorithm>

using namespace std;

class Solution {
public:
    int getWinner(vector<int>& arr, int k) {
        int winner = arr[0];
        int streak = 0;
        for (int i = 1; i < (int)arr.size(); i++) {
            if (arr[i] > winner) {
                winner = arr[i];
                streak = 1;
            } else {
                streak++;
            }
            if (streak == k) {
                return winner;
            }
        }
        return winner;
    }
};

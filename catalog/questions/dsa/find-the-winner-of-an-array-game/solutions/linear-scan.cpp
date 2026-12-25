#include <vector>

using namespace std;

class Solution {
public:
    int getWinner(vector<int>& arr, int k) {
        int champion = arr[0];
        int streak = 0;
        for (int i = 1; i < (int)arr.size(); i++) {
            int challenger = arr[i];
            if (challenger > champion) {
                champion = challenger;
                streak = 1;  // it has just won the round that made it champion
            } else {
                streak++;
            }
            if (streak == k) {
                return champion;
            }
        }
        // Everyone has been faced, so the champion is the largest number and never loses again.
        return champion;
    }
};

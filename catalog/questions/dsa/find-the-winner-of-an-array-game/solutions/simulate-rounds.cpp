#include <vector>

using namespace std;

class Solution {
public:
    int getWinner(vector<int>& arr, int k) {
        vector<int> line(arr);
        int streak = 0;
        // n wins in a row means the champion has beaten every other number, so it is the largest.
        while (streak < k && streak < (int)arr.size()) {
            int champion = line[0], challenger = line[1];
            int loser;
            if (champion > challenger) {
                streak++;
                loser = challenger;
                line.erase(line.begin() + 1);
            } else {
                streak = 1;
                loser = champion;
                line.erase(line.begin());
            }
            line.push_back(loser);
        }
        return line[0];
    }
};

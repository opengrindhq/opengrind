#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int findWinningPlayer(vector<int>& skills, int k) {
        int n = skills.size();
        deque<int> queue;
        for (int i = 1; i < n; i++) queue.push_back(i);
        int champion = 0;
        int streak = 0;
        while (streak < k) {
            int challenger = queue.front();
            queue.pop_front();
            int loser;
            if (skills[champion] > skills[challenger]) {
                loser = challenger;
                streak++;
            } else {
                loser = champion;
                champion = challenger;
                streak = 1;
            }
            queue.push_back(loser);
        }
        return champion;
    }
};

#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int findWinningPlayer(vector<int>& skills, int k) {
        int n = skills.size();
        int strongest = 0;
        for (int i = 1; i < n; i++) {
            if (skills[i] > skills[strongest]) strongest = i;
        }
        deque<int> waiting;
        for (int i = 1; i < n; i++) waiting.push_back(i);
        int champion = 0;
        int streak = 0;
        while (true) {
            if (champion == strongest) return champion;
            int challenger = waiting.front();
            waiting.pop_front();
            if (skills[champion] > skills[challenger]) {
                streak++;
                waiting.push_back(challenger);
            } else {
                waiting.push_back(champion);
                champion = challenger;
                streak = 1;
            }
            if (streak == k) return champion;
        }
    }
};

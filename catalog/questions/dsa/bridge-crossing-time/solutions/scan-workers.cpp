#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findCrossingTime(int n, int k, vector<vector<int>>& time) {
        vector<int> sums(k);  // a larger sum is a less efficient worker
        for (int i = 0; i < k; i++) sums[i] = time[i][0] + time[i][2];
        vector<string> bank(k, "left");
        vector<long long> readyAt(k, 0);  // the minute each worker finishes its step
        long long t = 0;
        int toPick = n, arrived = 0;
        while (true) {
            int w = -1;
            for (int i = 0; i < k; i++) {
                // Still busy, or no box left to fetch.
                if (readyAt[i] > t || (bank[i] == "left" && toPick == 0)) continue;
                if (w == -1) {
                    w = i;
                } else if (bank[i] != bank[w]) {
                    if (bank[i] == "right") w = i;  // the right bank goes first
                } else if (sums[i] >= sums[w]) {
                    w = i;  // a tie goes to the larger number
                }
            }
            if (w == -1) {
                // Nobody can cross yet, so wait for the next worker to finish a step.
                long long next = -1;
                for (long long minute : readyAt) {
                    if (minute > t && (next == -1 || minute < next)) next = minute;
                }
                t = next;
            } else if (bank[w] == "right") {
                t += time[w][2];
                arrived++;
                bank[w] = "left";
                readyAt[w] = t + time[w][3];
                if (arrived == n) return (int)t;
            } else {
                t += time[w][0];
                toPick--;
                bank[w] = "right";
                readyAt[w] = t + time[w][1];
            }
        }
    }
};

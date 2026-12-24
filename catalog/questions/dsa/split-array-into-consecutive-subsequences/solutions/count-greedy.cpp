#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(vector<int>& nums) {
        unordered_map<int, int> unused;
        unordered_map<int, int> runsEnding;  // how many runs end at each value; every one already has three numbers
        for (int x : nums) unused[x]++;
        for (int x : nums) {
            int left = unused[x];
            if (left == 0) continue;  // every copy is already booked by a run that started earlier
            unused[x]--;
            int before = x - 1;
            int end;
            if (runsEnding[before] > 0) {  // join a run
                runsEnding[before]--;
                end = x;
            } else {  // start a run, and book the two numbers it needs
                int middle = x + 1;
                end = x + 2;
                if (unused[middle] == 0 || unused[end] == 0) return false;
                unused[middle]--;
                unused[end]--;
            }
            runsEnding[end]++;
        }
        return true;
    }
};
